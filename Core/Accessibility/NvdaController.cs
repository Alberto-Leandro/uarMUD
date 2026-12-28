using System;
using System.Runtime.InteropServices;

namespace uarMUD.Core.Accessibility;

public static class NvdaController
{
    private const string DllName = "nvdaControllerClient.dll";

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
    private static extern int nvdaController_testIfRunning();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
    private static extern int nvdaController_speakText([MarshalAs(UnmanagedType.LPWStr)] string text);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
    private static extern int nvdaController_cancelSpeech();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
    private static extern int nvdaController_brailleMessage([MarshalAs(UnmanagedType.LPWStr)] string message);

    public static bool IsRunning()
    {
        try
        {
            int result = nvdaController_testIfRunning();
            System.Diagnostics.Debug.WriteLine($"NVDA Test: {result}");
            return result == 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"NVDA Error: {ex.Message}");
            return false;
        }
    }

    public static void Speak(string text)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"NVDA Speak: {text}");
            nvdaController_speakText(text);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"NVDA Speak Error: {ex.Message}");
        }
    }

    public static void Stop()
    {
        try
        {
            nvdaController_cancelSpeech();
        }
        catch { }
    }

    public static void Braille(string message)
    {
        try
        {
            nvdaController_brailleMessage(message);
        }
        catch { }
    }
}
