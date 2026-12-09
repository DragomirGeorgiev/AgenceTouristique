using System.Windows.Input;

namespace AgenceTouristique.ViewModeles;

public class CommandeAsynchrone : ICommand
{
    private readonly Func<object?, Task> _executeAsync;
    private readonly Func<object?, bool>? _canExecute;
    private bool _estEnCours;

    public event EventHandler? CanExecuteChanged;

    public CommandeAsynchrone(Func<Task> executeAsync, Func<bool>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(executeAsync);
        _executeAsync = _ => executeAsync();
        _canExecute = canExecute is null ? null : _ => canExecute();
    }

    public CommandeAsynchrone(Func<object?, Task> executeAsync, Func<object?, bool>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(executeAsync);
        _executeAsync = executeAsync;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) =>
        !_estEnCours && (_canExecute?.Invoke(parameter) ?? true);

    public async void Execute(object? parameter)
    {
        await ExecuterAsync(parameter);
    }

    public async Task ExecuterAsync(object? parameter = null)
    {
        if (!CanExecute(parameter))
            return;

        try
        {
            _estEnCours = true;
            LeverCanExecuteChanged();
            await _executeAsync(parameter);
        }
        finally
        {
            _estEnCours = false;
            LeverCanExecuteChanged();
        }
    }

    public void LeverCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}