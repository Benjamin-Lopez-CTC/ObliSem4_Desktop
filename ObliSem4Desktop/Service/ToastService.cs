namespace ObliSem4Desktop.Service
{
    public enum ToastKind
    {
        Info,
        Success,
        Error
    }

    public record ToastMessage(Guid Id, string Text, ToastKind Kind);

    // Servicio liviano de notificaciones toast en escritorio
    public class ToastService
    {
        private readonly List<ToastMessage> _messages = new();

        public IReadOnlyList<ToastMessage> Messages => _messages;

        public event Action? OnChange;

        public void ShowInfo(string text) => Add(text, ToastKind.Info);
        public void ShowSuccess(string text) => Add(text, ToastKind.Success);
        public void ShowError(string text) => Add(text, ToastKind.Error);

        public void Dismiss(Guid id)
        {
            var removed = _messages.RemoveAll(m => m.Id == id);
            if (removed > 0)
            {
                OnChange?.Invoke();
            }
        }

        private void Add(string text, ToastKind kind)
        {
            var item = new ToastMessage(Guid.NewGuid(), text, kind);
            _messages.Add(item);
            OnChange?.Invoke();

            _ = AutoDismissAsync(item.Id);
        }

        private async Task AutoDismissAsync(Guid id)
        {
            await Task.Delay(4000);
            Dismiss(id);
        }
    }
}
