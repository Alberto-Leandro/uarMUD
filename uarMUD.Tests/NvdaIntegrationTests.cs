using Xunit;
using uarMUD.Core.Accessibility;
using System.Runtime.InteropServices;

namespace uarMUD.Tests
{
    public class NvdaIntegrationTests
    {
        [Fact]
        public void TestNvdaConnection()
        {
            // O NVDA Controller retorna void (de acordo com a implementação atual em NvdaController.cs)
            // Simplesmente chamamos para verificar se não ocorre exceção catastrófica de DLL
            NvdaController.Speak("Teste de integração uarMUD");
        }

        [Fact]
        public void TestNvdaBraille()
        {
            NvdaController.Braille("Braille Test");
        }
    }
}
