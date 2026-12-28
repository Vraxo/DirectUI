using SharpGen.Runtime;
using Vortice.D3DCompiler;
using Vortice.Direct3D;

namespace DirectUI.Backends.Direct2D;

public static class ShaderCompiler
{
    public static Blob Compile(string source, string entryPoint, string profile)
    {
        Result compileResult = Compiler.Compile(
            source,
            null,
            null,
            entryPoint,
            "ShaderSource",
            profile,
            ShaderFlags.None,
            EffectFlags.None,
            out Blob? code,
            out Blob? error
        );

        if (compileResult.Failure)
        {
            string errorMessage = "Shader compilation failed";
            if (error is not null)
            {
                errorMessage = error.AsString();
                error.Dispose();
            }
            code?.Dispose();

            Console.WriteLine($"--- SHADER COMPILATION FAILED ---");
            Console.WriteLine($"Entry Point: {entryPoint}");
            Console.WriteLine($"Profile: {profile}");
            Console.WriteLine($"Error: {errorMessage}");
            Console.WriteLine("--- Shader Source ---");
            Console.WriteLine(source);
            Console.WriteLine("---------------------");

            throw new SharpGenException(compileResult, errorMessage);
        }

        error?.Dispose();

        if (code is null)
        {
            throw new InvalidOperationException("Shader compilation succeeded but the resulting blob is null.");
        }

        return code;
    }
}