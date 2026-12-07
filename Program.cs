using SimuladorEntregas;

public sealed class Acumulador
{
    public long Cantidad;
    public long SumaSegundos;
    public int Minimo = int.MaxValue;
    public int Maximo = int.MinValue;
    public long HastaTreintaMin;
    public long MasDeCuarentaYCinco;

    public void Agregar(int totalSegundos)
    {
        Cantidad++;
        SumaSegundos += totalSegundos;
        if (totalSegundos < Minimo) Minimo = totalSegundos;
        if (totalSegundos > Maximo) Maximo = totalSegundos;
        if (totalSegundos <= Simulador.LimiteTreintaSeg) HastaTreintaMin++;
        if (totalSegundos > Simulador.LimiteCuarentaYCincoSeg) MasDeCuarentaYCinco++;
    }

    public void Combinar(Acumulador otro)
    {
        Cantidad += otro.Cantidad;
        SumaSegundos += otro.SumaSegundos;
        if (otro.Minimo < Minimo) Minimo = otro.Minimo;
        if (otro.Maximo > Maximo) Maximo = otro.Maximo;
        HastaTreintaMin += otro.HastaTreintaMin;
        MasDeCuarentaYCinco += otro.MasDeCuarentaYCinco;
    }

    public bool IgualA(Acumulador o) =>
        Cantidad == o.Cantidad &&
        SumaSegundos == o.SumaSegundos &&
        Minimo == o.Minimo &&
        Maximo == o.Maximo &&
        HastaTreintaMin == o.HastaTreintaMin &&
        MasDeCuarentaYCinco == o.MasDeCuarentaYCinco;

    public double PromedioMinutos => Cantidad == 0 ? 0 : (double)SumaSegundos / Cantidad / 60.0;
    public double PorcentajeHasta30 => Cantidad == 0 ? 0 : 100.0 * HastaTreintaMin / Cantidad;
    public double PorcentajeMasDe45 => Cantidad == 0 ? 0 : 100.0 * MasDeCuarentaYCinco / Cantidad;
}

public static class Simulador
{
    public static readonly int[] BaseTramosSeg = { 8 * 60, 12 * 60, 5 * 60 };
    public const int Tramos = 3;
    public const int LimiteTreintaSeg = 30 * 60;
    public const int LimiteCuarentaYCincoSeg = 45 * 60;
    public const ulong Semilla = 20260101UL;

    public static int TiempoTramo(int baseSeg, int r)
    {
        if (r < 60) return baseSeg;
        if (r < 90) return baseSeg * 3 / 2;
        return baseSeg * 2;
    }

    public static int TiempoEntrega(int r1, int r2, int r3) =>
        TiempoTramo(BaseTramosSeg[0], r1) +
        TiempoTramo(BaseTramosSeg[1], r2) +
        TiempoTramo(BaseTramosSeg[2], r3);

    private static ulong SplitMix64(ulong x)
    {
        unchecked
        {
            x += 0x9E3779B97F4A7C15UL;
            x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
            x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
            return x ^ (x >> 31);
        }
    }

    public static byte[] GenerarDatos(int n)
    {
        var datos = new byte[(long)n * Tramos];

        for (int i = 0; i < n; i++)
        {
            for (int t = 0; t < Tramos; t++)
            {
                ulong h = SplitMix64(Semilla ^ (ulong)(i * (long)Tramos + t));
                datos[(long)i * Tramos + t] = (byte)(h % 100UL);
            }
        }

        return datos;
    }

    public static Acumulador Secuencial(byte[] datos, int n) =>
        SimuladorSecuencial.Ejecutar(datos, n);
}

public class Program
{
    public static void Main()
    {
        int[] tamanos = { 10_000, 100_000, 1_000_000 };
    }
}