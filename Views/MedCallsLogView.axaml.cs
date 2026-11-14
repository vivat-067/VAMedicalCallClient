// Базовые типы и реактивное программирование (.NET / System.Reactive)
// Avalonia UI
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
// ReactiveUI 24+ и интеграция с Avalonia 12.1
using ReactiveUI;                             
using ReactiveUI.Avalonia.Reactive;           // Базовый класс ReactiveUserControl<T>
using ReactiveUI.Reactive;                    
using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;     
using System.Reactive.Linq;                   // Для работы с Interaction
// Пространства имён проекта
using VAMedicalCallClient.Models;             
using VAMedicalCallClient.ViewModels;

namespace VAMedicalCallClient.Views;


public partial class MedCallsLogView : ReactiveUserControl<MedCallsLogViewModel>
{
    public MedCallsLogView()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (ViewModel is not { } vm) return;

            // 1. Обработчик диалога редактирования/создания заявки
            vm.ShowCallEditorInteraction
                .RegisterHandler(async interaction =>
                {
                    var dialog = new CallEditorWindow
                    {
                        ViewModel = interaction.Input
                    };

                    var ownerWindow = TopLevel.GetTopLevel(this) as Window;
                    var result = ownerWindow != null
                        ? await dialog.ShowDialog<MedicalCall?>(ownerWindow)
                        : null;

                    interaction.SetOutput(result);
                })
                .DisposeWith(disposables);

            // 2. Открытие формы редактирования по двойному клику на строке CallsDataGrid
            if (this.FindControl<DataGrid>("CallsDataGrid") is { } dataGrid)
            {
                Observable.FromEventPattern<TappedEventArgs>(
                        h => dataGrid.DoubleTapped += h,
                        h => dataGrid.DoubleTapped -= h)
                    .Select(ep => ep.EventArgs.Source as Visual)                    
                    .Where(source => source?.FindAncestorOfType<DataGridRow>() != null) // двойной клик строке таблицы
                    .Select(_ => Unit.Default)                    
                    .InvokeCommand(vm.EditCallCommand)
                    .DisposeWith(disposables);
            }
        });
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }


}
