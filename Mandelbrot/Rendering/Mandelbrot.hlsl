
// ==========================================================
// Mandelbrot procedurale — Direct2D / Win2D PixelShaderEffect
// Nessuna input texture; usa gli helper di d2d1effecthelpers.hlsli.
// ==========================================================

// 0 input e richiesta di SCENE_POSITION (DIPs) per mappare la vista
#define D2D_INPUT_COUNT 0
#define D2D_REQUIRES_SCENE_POSITION

// Helper di Direct2D per effect shader linking e funzioni D2D*
// (L'include deve venire dopo i #define sopra.)
#include "d2d1effecthelpers.hlsli"

// Costant buffer (uniforms) — b0.
// Imposta questi valori da Win2D via PixelShaderEffect.Properties.
cbuffer constants : register(b0)
{
    // scale: unità complesse per DIP (es. 3.0 / viewportWidthInDIPs)
	float scale;

    // translate: centro complesso (Re, Im)
	float2 translate;

    // Iterazioni massime
	int maxIter;

    // Shift di tonalità [0..1] per la palette
	float hueShift;
}

// HSV → RGB (float32)
float3 HSVtoRGB(float h, float s, float v)
{
	float3 k = float3(1.0, 2.0 / 3.0, 1.0 / 3.0);
	float3 p = abs(frac(float3(h, h, h) + k) * 6.0 - 3.0);
	return v * lerp(float3(1.0, 1.0, 1.0), saturate(p - 1.0), s);
}

// Entry-point del pixel shader (macro D2D)
D2D_PS_ENTRY(main)
{
// Posizione corrente in scena (DIPs)
float2 pos = D2DGetScenePosition().xy;

// pos contiene la scena in pixels.



// Mappatura DIPs → piano complesso: c = translate + pos * scale
float2 c = translate + pos * scale;

    // Iterazione: z_{n+1} = z_n^2 + c, z0 = 0
float2 z = float2(0.0, 0.0);
float zx2 = 0.0;
float zy2 = 0.0;

const float escape2 = 4.0; // r^2 con r=2
int n = 0;


     [loop]
    for (n = 0; n < maxIter && (zx2 + zy2) <= escape2; n++)
    {




         float zx = z.x;
         float zy = z.y;



         float new_zx = zx2 - zy2 + c.x;
         float new_zy = 2.0 * zx * zy + c.y;



         z = float2(new_zx, new_zy);


         zx2 = z.x * z.x;
         zy2 = z.y * z.y;

    }


    // Colorazione smooth: n + 1 - log2(log(|z|))
float t;
    if (n < maxIter)
    {
float mod2 = zx2 + zy2;
float logmod = 0.5 * log(max(mod2, 1e-12)); // evita log(0)
float smooth = (n + 1) - log2(logmod);
        t = saturate(smooth / maxIter);
    }
    else
    {
        t = 0.0; // interno nero
    }

    // Palette HSV
float hue = frac(hueShift + t); // [0,1)
float sat = 0.90;
float val = (n == maxIter) ? 0.0 : 1.0;

float3 rgb = HSVtoRGB(hue, sat, val);

    // Output premoltiplicato con alpha=1 (opaco)
    return float4(rgb, 1.0);
}
