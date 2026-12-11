// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.InteropServices;

namespace VdReplay.Core.Data;

/// <summary>
/// Minutowa świeca z ticków. Rekord stały (60 B) — zapisywany 1:1 do cache.
/// Time = początek minuty (epoch s UTC). Buy/Sell = wolumen agresora K/S, DMax/DMin = ekstrema
/// narastającej delty w minucie (start od pierwszego ticka minuty, nie od zera).
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct M1Bar
{
    public long Time;
    public double Open, High, Low, Close;
    public int Volume, Buy, Sell, DMax, DMin;

    public const int Size = 60;
}
