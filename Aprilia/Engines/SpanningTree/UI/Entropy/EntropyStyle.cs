using System;
using Aprilia.Engines.SpanningTree.Theme;
using Aprilia.Engines.SpanningTree.TorrentLayer;
using Aprilia.Interfaces;
using Aprilia.Models;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Aprilia.Engines.SpanningTree.UI.Entropy;

public class EntropyStyle
{
    public ResNote ResolutionNote { get; }
    public LinearGradientBrush BGLayer { get; }
    public RadialGradientBrush[] GlowPalette { get; }
    public SolidColorBrush[] CorePalette { get; }



    public double DotRadius { get; } 
    public double DotGlowRadius { get; }
    public double DotGlowRatio { get; }
    public int LUTCount { get; }
    
    public RenderTargetBitmap[] CachedDots { get; }
    
    // Standard baseline DPI for 1x scaling in Avalonia
    private readonly Vector _baselineDpi = new Vector(96, 96);

    public EntropyStyle(TorrentLayerLoader loader)
    {
        ResolutionNote = loader.CreateNewLayer(ThemeGroup.Entropy, TLName.Entropy).ResolutionNote;
        
        Color colorStart = Color.FromArgb(255, 255, 0, 144);  // Pink
        Color colorEnd = Color.FromArgb(255, 255, 104, 10);   // Orange

        BGLayer = new LinearGradientBrush()
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), //top-left
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),//bottom-right
            Opacity = 0.8,
            GradientStops = new GradientStops
            {
                new GradientStop(colorStart, 0.0),
                
                new GradientStop(colorEnd, 1.0),
            }
        };

        LUTCount = 100;
        GlowPalette = new RadialGradientBrush[LUTCount];
        CorePalette = new SolidColorBrush[LUTCount];
        DotRadius = 2.5;
        DotGlowRatio = 3;
        DotGlowRadius = DotRadius * DotGlowRatio;

        CachedDots = new RenderTargetBitmap[LUTCount];
        GeneratePalette(colorStart, colorEnd);
    }

    private void GeneratePalette(Color colorStart, Color colorEnd)
    {
        int bitmapSize = (int)Math.Ceiling(DotGlowRadius * 2);
        double center = bitmapSize / 2.0;
        
        for (int i = 0; i < LUTCount; i++)
        {
            double amount = i / (double)LUTCount; 
            Color color = InterpolateColor(colorStart, colorEnd, amount);
            CorePalette[i] = new SolidColorBrush(color);
            GlowPalette[i] = new RadialGradientBrush()
            {
                Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                // Avalonia 11 Fix:
                RadiusX = new RelativeScalar(0.5, RelativeUnit.Relative), 
                RadiusY = new RelativeScalar(0.5, RelativeUnit.Relative), 
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 0.0),
                    new GradientStop(Color.FromArgb(200, color.R, color.G, color.B), DotRadius/DotGlowRadius),
                    new GradientStop(Color.FromArgb((byte)(200/3), color.R, color.G, color.B), (((DotGlowRadius-DotRadius)/3)+DotRadius)/DotGlowRadius),
                    new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1.0),
                }
            };
            
            // generate  cache.
            var rtb = new RenderTargetBitmap(new PixelSize(bitmapSize, bitmapSize), _baselineDpi);
            using (var ctx = rtb.CreateDrawingContext())
            {
                
                ctx.DrawEllipse(GlowPalette[i], null, new Point(center, center), DotGlowRadius, DotGlowRadius);
                ctx.DrawEllipse(CorePalette[i], null, new Point(center, center), DotRadius, DotRadius);
            }
            
            CachedDots[i] = rtb;

        }
    }

    private Color InterpolateColor(Color c1, Color c2, double amount)
    {
        byte r = (byte)(c1.R + (c2.R - c1.R) * amount);
        byte g = (byte)(c1.G + (c2.G - c1.G) * amount);
        byte b = (byte)(c1.B + (c2.B - c1.B) * amount);
        return Color.FromArgb(255, r, g, b);
    }
}