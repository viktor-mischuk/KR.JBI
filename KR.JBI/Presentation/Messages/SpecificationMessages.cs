using KR.JBI.Presentation.ViewModels;

namespace KR.JBI.Presentation.Messages;

// сообщение о смене выбранного узла в CAD-дереве спецификации
public record SelectedNodeChangedMessage(SpecificationNodeViewModel SelectedNode);
