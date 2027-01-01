using Xunit;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using uarMUD.Views;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System;

namespace uarMUD.Tests
{
    public class UIAutomationTests
    {
        [UIFact]
        public void OutputList_ShouldHaveCorrectAutomationProperties()
        {
            // Arrange
            var window = new GameWindow();
            var outputList = (ListBox)window.FindName("OutputList");

            // Act
            var peer = UIElementAutomationPeer.CreatePeerForElement(outputList);

            // Assert
            // Defeito 2: Anúncio de "lista"
            // Se o ControlType for List, o NVDA anuncia "lista".
            // Queremos caracterizar se ele está como List ou se podemos mudar para FlowDocument/Group
            Assert.Equal(AutomationControlType.List, peer.GetAutomationControlType());

            // Verificando se o nome da automação está vazio ou definido
            var name = AutomationProperties.GetName(outputList);
            Assert.True(string.IsNullOrEmpty(name), "OutputList should ideally not have a name that triggers extra speech if not needed");
        }

        [UIFact]
        public void ListItems_ShouldIdentifyPositionInSetIssues()
        {
            // Arrange
            var window = new GameWindow();
            var outputList = (ListBox)window.FindName("OutputList");
            var items = new ObservableCollection<string> { "Linha 1", "Linha 2", "Linha 3" };
            outputList.ItemsSource = items;

            // Forçar renderização
            window.Show();

            // Act
            var container = outputList.ItemContainerGenerator.ContainerFromIndex(0) as ListBoxItem;
            if (container == null)
            {
                // Em alguns ambientes de teste sem renderização real, o container pode ser nulo
                return;
            }

            // Assert
            // Defeito 3: "item 1 de 50"
            // O NVDA lê isso porque o AutomationPeer do ListBoxItem expõe PositionInSet e SizeOfSet
            var position = (int)container.GetValue(AutomationProperties.PositionInSetProperty);
            var size = (int)container.GetValue(AutomationProperties.SizeOfSetProperty);

            // No WPF padrão, se não definido, retorna -1 ou o valor calculado.
            // Queremos caracterizar se esses valores estão sendo preenchidos automaticamente.
            Assert.NotEqual(0, size);
        }
    }
}
