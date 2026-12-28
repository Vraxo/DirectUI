using DirectUI.Core;
using SharpGen.Runtime;
using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DirectWrite;
using Vortice.DXGI;
using Vortice.Mathematics;
using InputElementDescription = Vortice.Direct3D11.InputElementDescription;

namespace DirectUI.Backends.Direct2D;

internal sealed class Direct2DCube : IDisposable
{
    private readonly DuiGraphicsDevice _graphicsDevice;
    private ID3D11Buffer? _cubeVertexBuffer;
    private ID3D11Buffer? _cubeIndexBuffer;
    private ID3D11Buffer? _cubeConstantBuffer;
    private ID3D11VertexShader? _cubeVertexShader;
    private ID3D11PixelShader? _cubePixelShader;
    private ID3D11InputLayout? _cubeInputLayout;
    private ID3D11RasterizerState? _cubeRasterizerState;
    private ID3D11DepthStencilState? _cubeDepthStencilState;

    internal Direct2DCube(DuiGraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        CreateCubeResources();
    }

    private void CreateCubeResources()
    {
        var d3dDevice = _graphicsDevice.D3DDevice;
        if (d3dDevice is null)
        {
            Console.WriteLine("Cannot create cube resources: D3DDevice is null.");
            return;
        }

        var vertices = new[]
        {
            new Vector4(-1.0f,  1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 0.0f, 1.0f),
            new Vector4( 1.0f,  1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 0.0f, 1.0f),
            new Vector4( 1.0f, -1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 0.0f, 1.0f),
            new Vector4(-1.0f, -1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 0.0f, 1.0f),

            new Vector4( 1.0f,  1.0f, 1.0f, 1.0f), new Vector4(0.0f, 1.0f, 0.0f, 1.0f),
            new Vector4(-1.0f,  1.0f, 1.0f, 1.0f), new Vector4(0.0f, 1.0f, 0.0f, 1.0f),
            new Vector4(-1.0f, -1.0f, 1.0f, 1.0f), new Vector4(0.0f, 1.0f, 0.0f, 1.0f),
            new Vector4( 1.0f, -1.0f, 1.0f, 1.0f), new Vector4(0.0f, 1.0f, 0.0f, 1.0f),

            new Vector4(-1.0f, 1.0f,  1.0f, 1.0f), new Vector4(0.0f, 0.0f, 1.0f, 1.0f),
            new Vector4( 1.0f, 1.0f,  1.0f, 1.0f), new Vector4(0.0f, 0.0f, 1.0f, 1.0f),
            new Vector4( 1.0f, 1.0f, -1.0f, 1.0f), new Vector4(0.0f, 0.0f, 1.0f, 1.0f),
            new Vector4(-1.0f, 1.0f, -1.0f, 1.0f), new Vector4(0.0f, 0.0f, 1.0f, 1.0f),

            new Vector4(-1.0f, -1.0f, -1.0f, 1.0f), new Vector4(1.0f, 1.0f, 0.0f, 1.0f),
            new Vector4( 1.0f, -1.0f, -1.0f, 1.0f), new Vector4(1.0f, 1.0f, 0.0f, 1.0f),
            new Vector4( 1.0f, -1.0f,  1.0f, 1.0f), new Vector4(1.0f, 1.0f, 0.0f, 1.0f),
            new Vector4(-1.0f, -1.0f,  1.0f, 1.0f), new Vector4(1.0f, 1.0f, 0.0f, 1.0f),

            new Vector4(-1.0f,  1.0f,  1.0f, 1.0f), new Vector4(0.0f, 1.0f, 1.0f, 1.0f),
            new Vector4(-1.0f,  1.0f, -1.0f, 1.0f), new Vector4(0.0f, 1.0f, 1.0f, 1.0f),
            new Vector4(-1.0f, -1.0f, -1.0f, 1.0f), new Vector4(0.0f, 1.0f, 1.0f, 1.0f),
            new Vector4(-1.0f, -1.0f,  1.0f, 1.0f), new Vector4(0.0f, 1.0f, 1.0f, 1.0f),

            new Vector4( 1.0f,  1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 1.0f, 1.0f),
            new Vector4( 1.0f,  1.0f,  1.0f, 1.0f), new Vector4(1.0f, 0.0f, 1.0f, 1.0f),
            new Vector4( 1.0f, -1.0f,  1.0f, 1.0f), new Vector4(1.0f, 0.0f, 1.0f, 1.0f),
            new Vector4( 1.0f, -1.0f, -1.0f, 1.0f), new Vector4(1.0f, 0.0f, 1.0f, 1.0f)
        };

        var indices = new ushort[]
        {
            0,  1,  2,      0,  2,  3,
            4,  5,  6,      4,  6,  7,
            8,  9,  10,     8,  10, 11,
            12, 13, 14,     12, 14, 15,
            16, 17, 18,     16, 18, 19,
            20, 21, 22,     20, 22, 23
        };

        _cubeVertexBuffer = d3dDevice.CreateBuffer(vertices, BindFlags.VertexBuffer);
        _cubeIndexBuffer = d3dDevice.CreateBuffer(indices, BindFlags.IndexBuffer);

        using var vertexShaderByteCode = ShaderCompiler.Compile(
@"
cbuffer ConstantBuffer : register(b0)
{
    matrix WorldViewProjection;
}

struct VS_Input
{
    float4 Position : POSITION;
    float4 Color : COLOR;
};

struct PS_Input
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR;
};

PS_Input VS(VS_Input input)
{
    PS_Input output;
    output.Position = mul(input.Position, WorldViewProjection);
    output.Color = input.Color;
    return output;
}
", "VS", "vs_5_0");

        using var pixelShaderByteCode = ShaderCompiler.Compile(
@"
struct PS_Input
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR;
};

float4 PS(PS_Input input) : SV_TARGET
{
    return input.Color;
}
", "PS", "ps_5_0");

        byte[] vsBytes = vertexShaderByteCode.AsBytes();
        byte[] psBytes = pixelShaderByteCode.AsBytes();

        _cubeVertexShader = d3dDevice.CreateVertexShader(vsBytes);
        _cubePixelShader = d3dDevice.CreatePixelShader(psBytes);

        var inputElements = new[]
        {
            new InputElementDescription("POSITION", 0, Format.R32G32B32A32_Float, 0, 0),
            new InputElementDescription("COLOR", 0, Format.R32G32B32A32_Float, 16, 0)
        };

        _cubeInputLayout = d3dDevice.CreateInputLayout(inputElements, vsBytes);
        _cubeConstantBuffer = d3dDevice.CreateBuffer(new BufferDescription(64, BindFlags.ConstantBuffer));

        var rasterizerDesc = new RasterizerDescription(CullMode.Back, Vortice.Direct3D11.FillMode.Solid);
        _cubeRasterizerState = d3dDevice.CreateRasterizerState(rasterizerDesc);

        var depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = true,
            DepthWriteMask = DepthWriteMask.All,
            DepthFunc = ComparisonFunction.Less,
            StencilEnable = false
        };
        _cubeDepthStencilState = d3dDevice.CreateDepthStencilState(depthStencilDesc);
    }

    internal void DrawCube(Vector2 renderTargetSize)
    {
        var d3dDevice = _graphicsDevice.D3DDevice;
        var d3dContext = _graphicsDevice.D3DContext;
        var swapChain = _graphicsDevice.SwapChain;
        var depthStencilView = _graphicsDevice.DepthStencilView;

        if (d3dDevice is null || d3dContext is null || swapChain is null || depthStencilView is null) return;
        if (_cubeConstantBuffer is null || _cubeInputLayout is null || _cubeVertexShader is null || _cubePixelShader is null || _cubeVertexBuffer is null || _cubeIndexBuffer is null || _cubeRasterizerState is null || _cubeDepthStencilState is null)
        {
            return;
        }

        if (renderTargetSize.Y < 1.0f)
        {
            return;
        }

        var view = Matrix4x4.CreateLookAt(new Vector3(0, 0, -5), Vector3.Zero, Vector3.UnitY);

        float aspectRatio = renderTargetSize.X / renderTargetSize.Y;
        float viewHeight = 4.0f;
        float viewWidth = viewHeight * aspectRatio;
        var proj = Matrix4x4.CreateOrthographic(viewWidth, viewHeight, 0.1f, 100.0f);

        var world = Matrix4x4.CreateFromYawPitchRoll(
            (float)DateTime.Now.TimeOfDay.TotalSeconds,
            (float)DateTime.Now.TimeOfDay.TotalSeconds / 2f,
            (float)DateTime.Now.TimeOfDay.TotalSeconds / 3f);

        var worldViewProj = Matrix4x4.Transpose(world * view * proj);
        d3dContext.UpdateSubresource(worldViewProj, _cubeConstantBuffer);

        d3dContext.RSSetViewport(new Viewport(renderTargetSize.X, renderTargetSize.Y));
        d3dContext.RSSetState(_cubeRasterizerState);
        d3dContext.OMSetDepthStencilState(_cubeDepthStencilState);

        d3dContext.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        d3dContext.IASetInputLayout(_cubeInputLayout);
        d3dContext.VSSetShader(_cubeVertexShader);
        d3dContext.VSSetConstantBuffer(0, _cubeConstantBuffer);
        d3dContext.PSSetShader(_cubePixelShader);
        d3dContext.IASetVertexBuffer(0, _cubeVertexBuffer, 32);
        d3dContext.IASetIndexBuffer(_cubeIndexBuffer, Format.R16_UInt, 0);

        using (var backBuffer = swapChain.GetBuffer<ID3D11Texture2D>(0))
        {
            using var renderTargetView = d3dDevice.CreateRenderTargetView(backBuffer);
            d3dContext.ClearRenderTargetView(renderTargetView, Colors.CornflowerBlue);
            d3dContext.ClearDepthStencilView(depthStencilView, DepthStencilClearFlags.Depth, 1.0f, 0);
            d3dContext.OMSetRenderTargets([renderTargetView], depthStencilView);
            d3dContext.DrawIndexed(36, 0, 0);
        }

        d3dContext.OMSetRenderTargets(new ID3D11RenderTargetView(0));

        d3dContext.Flush();
    }

    public void Dispose()
    {
        _cubeVertexBuffer?.Dispose();
        _cubeIndexBuffer?.Dispose();
        _cubeConstantBuffer?.Dispose();
        _cubeVertexShader?.Dispose();
        _cubePixelShader?.Dispose();
        _cubeInputLayout?.Dispose();
        _cubeRasterizerState?.Dispose();
        _cubeDepthStencilState?.Dispose();
    }
}
