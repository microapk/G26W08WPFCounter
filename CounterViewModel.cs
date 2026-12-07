using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W08WPFCounter;

public partial class CounterViewModel(CounterModel model) : ObservableObject {

    // Count가 바뀔 때마다 감소/초기화 버튼의 활성화 조건을 다시 검사
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetCommand))]
    private int _count = model.Count;

    [RelayCommand]
    private void Increment() => Count = model.Increment();

    // 응용: Count가 0이면 감소/초기화 버튼 비활성화
    private bool CanDecrement() => Count > 0;

    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Decrement() => Count = model.Decrement();

    // 응용: 초기화 명령 추가
    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Reset() => Count = model.Reset();
}
