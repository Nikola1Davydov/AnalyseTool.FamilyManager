using System.ComponentModel;
using AnalyseTool.Sdk;
using QRCoder;

namespace Examples.Qr;

/// <summary>
/// Uses a library: lib\QRCoder.dll. One or two DLLs without dependencies of their own fit into lib\; a NuGet package
/// that brings others needs a project and a compiled DLL: see the guide for authors.
/// </summary>
[RevitCommand(
    Description = "Makes a QR code of a text and returns it as a PNG data URI. Does not touch the model.",
    ReadOnly = true,
    InputType = typeof(Input),
    OutputType = typeof(QrCode))]
public sealed class MakeQrCode : IRevitTask
{
    public Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken)
    {
        var text = context.Payload.As<Input>()?.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Type a link or a text.");
        }

        // No RunInRevitAsync: nothing here needs the Revit API, so Revit does not wait for it
        using var data = QRCodeGenerator.GenerateQrCode(text, QRCodeGenerator.ECCLevel.M);
        using var png = new PngByteQRCode(data);
        return Task.FromResult<object?>(new QrCode("data:image/png;base64," + Convert.ToBase64String(png.GetGraphic(12))));
    }

    public sealed record Input
    {
        [Description("The link or text to encode.")]
        public string? Text { get; init; }
    }
}

public sealed record QrCode(string DataUri);
