using System;
using System.Runtime.InteropServices;
using Silk.NET.Core.Native;
using Silk.NET.Direct3D11;
using Silk.NET.DXGI;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using SilkNet2DEngine.Scences;

namespace SilkNet2DEngine;

unsafe class Program
{
    private static IWindow? _window;
    private static ID3D11Device* _device;
    private static ID3D11DeviceContext* _deviceContext;
    private static IDXGISwapChain* _swapChain;
    private static ID3D11RenderTargetView* _renderTargetView;
    private static ID3D11Texture2D* _stagingTexture;
    private static ID3D11Texture2D* _backBufferTexture;
    private static D3D11 _d3d11 = null!;
    private static DXGI _dxgi = null!;
    
    // Framebuffer for CPU-side pixel manipulation
    private static uint[] _framebuffer = null!;
    private static int _width;
    private static int _height;
    
    // Rendering components
    private static Renderer2D _renderer2D = null!;
    private static Renderer3D _renderer3D = null!;
    
    // Current active scene
    private static IScene _currentScene = null!;

    static void Main(string[] args)
    {
        // Create window options
        var options = WindowOptions.Default;
        options.Size = new Vector2D<int>(800, 600);
        options.Title = "Silk.NET 3D Engine - Spinning Cubes";
        
        // Create the window
        _window = Window.Create(options);
        
        // Initialize Silk.NET APIs
        _d3d11 = D3D11.GetApi(_window);
        _dxgi = DXGI.GetApi(_window);
        
        // Set up event handlers
        _window.Load += OnLoad;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
        _window.Resize += OnResize;
        
        // Run the window
        _window.Run();
        
        // Cleanup
        _window.Dispose();
        _d3d11.Dispose();
        _dxgi.Dispose();
    }

    private static void OnLoad()
    {
        Console.WriteLine("Window loaded, initializing Direct3D...");
        InitializeD3D();
        
        // Initialize rendering components
        _renderer2D = new Renderer2D(_framebuffer, _width, _height);
        _renderer3D = new Renderer3D(_renderer2D, _width, _height);

        // Load the spinning cubes scene
        _currentScene = new SpinningCubesScene();
        //_currentScene = new ShapesScene();
        _currentScene.Initialize();
        
        Console.WriteLine("Scene initialized: SpinningCubesScene");
    }

    private static void InitializeD3D()
    {
        // Create device and device context
        D3DFeatureLevel featureLevel = D3DFeatureLevel.Level111;
        D3DFeatureLevel* featureLevelPtr = &featureLevel;
        
        ID3D11Device* device;
        ID3D11DeviceContext* deviceContext;
        
        var result = _d3d11.CreateDevice(
            null,
            D3DDriverType.Hardware,
            Software: 0,
            (uint)CreateDeviceFlag.Debug,
            featureLevelPtr,
            1,
            D3D11.SdkVersion,
            &device,
            null,
            &deviceContext
        );

        if (result < 0)
        {
            throw new Exception($"Failed to create D3D11 device. HRESULT: {result:X}");
        }

        _device = device;
        _deviceContext = deviceContext;

        Console.WriteLine("D3D11 Device created successfully");

        // Store window dimensions
        _width = _window!.Size.X;
        _height = _window.Size.Y;
        
        // Initialize framebuffer
        _framebuffer = new uint[_width * _height];

        // Create swap chain
        CreateSwapChain();
        
        // Create render target view
        CreateRenderTargetView();
        
        // Create staging texture for CPU-side pixel manipulation
        CreateStagingTexture();
    }

    private static void CreateSwapChain()
    {
        // Get DXGI factory
        IDXGIFactory* factory;
        var factoryGuid = IDXGIFactory.Guid;
        _dxgi.CreateDXGIFactory(&factoryGuid, (void**)&factory);

        // Get window handle
        var hwnd = _window!.Native!.Win32!.Value.Hwnd;

        // Create swap chain description
        var swapChainDesc = new SwapChainDesc
        {
            BufferDesc = new ModeDesc
            {
                Width = (uint)_window.Size.X,
                Height = (uint)_window.Size.Y,
                RefreshRate = new Rational { Numerator = 60, Denominator = 1 },
                Format = Format.FormatR8G8B8A8Unorm
            },
            SampleDesc = new SampleDesc
            {
                Count = 1,
                Quality = 0
            },
            BufferUsage = DXGI.UsageRenderTargetOutput,
            BufferCount = 2,
            OutputWindow = hwnd,
            Windowed = 1,
            SwapEffect = SwapEffect.FlipDiscard,
            Flags = 0
        };

        IDXGISwapChain* swapChain;
        var result = factory->CreateSwapChain((IUnknown*)_device, &swapChainDesc, &swapChain);
        
        if (result < 0)
        {
            throw new Exception($"Failed to create swap chain. HRESULT: {result:X}");
        }

        _swapChain = swapChain;
        factory->Release();

        Console.WriteLine("Swap chain created successfully");
    }

    private static void CreateRenderTargetView()
    {
        // Get back buffer from swap chain
        ID3D11Texture2D* backBuffer;
        var texture2DGuid = ID3D11Texture2D.Guid;
        _swapChain->GetBuffer(0, &texture2DGuid, (void**)&backBuffer);

        // Keep reference for rendering
        _backBufferTexture = backBuffer;

        // Create render target view
        ID3D11RenderTargetView* renderTargetView;
        var result = _device->CreateRenderTargetView((ID3D11Resource*)backBuffer, null, &renderTargetView);
        
        if (result < 0)
        {
            throw new Exception($"Failed to create render target view. HRESULT: {result:X}");
        }
        
        _renderTargetView = renderTargetView;

        // Set the render target
        fixed (ID3D11RenderTargetView** pRenderTargetView = &_renderTargetView)
        {
            _deviceContext->OMSetRenderTargets(1, pRenderTargetView, null);
        }

        // Set viewport
        var viewport = new Viewport
        {
            TopLeftX = 0,
            TopLeftY = 0,
            Width = _window!.Size.X,
            Height = _window.Size.Y,
            MinDepth = 0.0f,
            MaxDepth = 1.0f
        };
        _deviceContext->RSSetViewports(1, &viewport);

        Console.WriteLine("Render target view created successfully");
    }

    private static void CreateStagingTexture()
    {
        // Create a default usage texture that can be updated with UpdateSubresource
        var textureDesc = new Texture2DDesc
        {
            Width = (uint)_width,
            Height = (uint)_height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.FormatR8G8B8A8Unorm,
            SampleDesc = new SampleDesc { Count = 1, Quality = 0 },
            Usage = Usage.Default,
            BindFlags = (uint)BindFlag.ShaderResource,
            CPUAccessFlags = 0,
            MiscFlags = 0
        };

        ID3D11Texture2D* stagingTexture;
        var result = _device->CreateTexture2D(&textureDesc, null, &stagingTexture);
        
        if (result < 0)
        {
            throw new Exception($"Failed to create staging texture. HRESULT: {result:X}");
        }

        _stagingTexture = stagingTexture;
        Console.WriteLine("Staging texture created successfully");
    }

    private static void UpdateTexture()
    {
        // Update the staging texture using UpdateSubresource
        fixed (uint* pFramebuffer = _framebuffer)
        {
            uint rowPitch = (uint)(_width * 4); // 4 bytes per pixel (RGBA)
            uint depthPitch = (uint)(_width * _height * 4);
            
            _deviceContext->UpdateSubresource(
                (ID3D11Resource*)_stagingTexture,
                0,
                null,
                pFramebuffer,
                rowPitch,
                depthPitch
            );
        }
    }

    private static void OnRender(double deltaTime)
    {
        // Update the scene
        _currentScene.Update(deltaTime);
        
        // Render the scene
        _currentScene.Render(_renderer2D, _renderer3D);

        // Update the staging texture with our framebuffer
        UpdateTexture();

        // Copy staging texture to back buffer
        _deviceContext->CopyResource((ID3D11Resource*)_backBufferTexture, (ID3D11Resource*)_stagingTexture);

        // Present the back buffer to the screen (no vsync)
        _swapChain->Present(0, 0);
    }

    private static void OnResize(Vector2D<int> newSize)
    {
        if (_swapChain == null || _device == null || _deviceContext == null)
            return;

        Console.WriteLine($"Window resized to {newSize.X}x{newSize.Y}");

        // Update dimensions
        _width = newSize.X;
        _height = newSize.Y;
        
        // Recreate framebuffer
        _framebuffer = new uint[_width * _height];

        // Release staging texture
        if (_stagingTexture != null)
        {
            _stagingTexture->Release();
            _stagingTexture = null;
        }

        // Release render target view
        if (_renderTargetView != null)
        {
            ID3D11RenderTargetView** nullRtv = null;
            _deviceContext->OMSetRenderTargets(0, nullRtv, null);
            _renderTargetView->Release();
            _renderTargetView = null;
        }
        
        // Release back buffer
        if (_backBufferTexture != null)
        {
            _backBufferTexture->Release();
            _backBufferTexture = null;
        }

        // Resize swap chain buffers
        _swapChain->ResizeBuffers(0, (uint)newSize.X, (uint)newSize.Y, Format.FormatUnknown, 0);

        // Recreate render target view
        CreateRenderTargetView();
        
        // Recreate staging texture
        CreateStagingTexture();
        
        // Update renderer dimensions
        _renderer2D.UpdateDimensions(_framebuffer, _width, _height);
        _renderer3D.UpdateDimensions(_width, _height);
        
        // Notify scene of resize
        _currentScene.OnResize(_width, _height);
    }

    private static void OnClosing()
    {
        Console.WriteLine("Cleaning up resources...");

        // Release all D3D11 resources
        if (_stagingTexture != null)
        {
            _stagingTexture->Release();
        }
        if (_renderTargetView != null)
        {
            _renderTargetView->Release();
        }
        if (_backBufferTexture != null)
        {
            _backBufferTexture->Release();
        }
        if (_swapChain != null)
        {
            _swapChain->Release();
        }
        if (_deviceContext != null)
        {
            _deviceContext->Release();
        }
        if (_device != null)
        {
            _device->Release();
        }
    }
}
