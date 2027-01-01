using Xunit;
using uarMUD.Core.Accessibility;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace uarMUD.Tests
{
    public class MockDriver : IScreenReaderDriver
    {
        public List<string> SpokenTexts { get; } = new();
        public int StopCalls { get; private set; }

        public void Speak(string text) => SpokenTexts.Add(text);
        public void Braille(string text) { }
        public void Stop() => StopCalls++;
    }

    public class ScreenReaderTests
    {
        [Fact]
        public async Task QueueSpeech_ShouldAddMessageToDriver()
        {
            // Arrange
            var mock = new MockDriver();
            var manager = new ScreenReaderOutputManager(mock);
            string message = "Você está em uma floresta.";

            // Act
            manager.QueueSpeech(message);

            // Aguarda o processamento da fila (que roda em Task.Run)
            await Task.Delay(150);

            // Assert
            Assert.Contains(message, mock.SpokenTexts);
        }

        [Fact]
        public async Task QueueSpeech_WithInterrupt_ShouldClearQueueAndCallStop()
        {
            // Arrange
            var mock = new MockDriver();
            var manager = new ScreenReaderOutputManager(mock);
            manager.QueueSpeech("Mensagem 1");

            // Act
            manager.QueueSpeech("Mensagem 2", interrupt: true);
            await Task.Delay(150);

            // Assert
            Assert.True(mock.StopCalls > 0);
            Assert.Contains("Mensagem 2", mock.SpokenTexts);
        }

        [Fact]
        public async Task AutoSpeakEnabled_False_ShouldNotSpeak()
        {
            // Arrange
            var mock = new MockDriver();
            var manager = new ScreenReaderOutputManager(mock);
            manager.AutoSpeakEnabled = false;

            // Act
            manager.QueueSpeech("Não deve ser falado");
            await Task.Delay(150);

            // Assert
            Assert.Empty(mock.SpokenTexts);
        }
    }
}
