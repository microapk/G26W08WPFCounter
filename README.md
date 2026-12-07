# G26W08WPFCounter

WPF 카운터를 MVVM 아키텍처로 바꾼 프로젝트

- 과목: 비주얼 프로그래밍
- 주차: 10주차 (MVVM)
- 환경: Visual Studio, .NET 10, C#

## 수업에서 배운 내용

- Model, View, ViewModel의 역할 분리
- CommunityToolkit.Mvvm의 `[ObservableProperty]`, `[RelayCommand]`
- DataContext에 ViewModel을 연결하고 XAML에서 Binding / Command로 사용

## 응용한 내용

- 초기화 버튼 추가 (`ResetCommand`)
- Count가 0이면 감소 / 초기화 버튼 비활성화 (`CanExecute`, `NotifyCanExecuteChangedFor`)

## 주요 파일

| 파일 | 역할 |
| --- | --- |
| `CounterModel.cs` | Count 값과 증가 / 감소 / 초기화 로직 |
| `CounterViewModel.cs` | View에 제공하는 Count 속성과 Command 3개 |
| `MainWindow.xaml` | 화면. Code-behind 없이 바인딩만 사용 |
| `MainWindow.xaml.cs` | DataContext에 ViewModel 연결 |

## 실행 방법

1. `G26W08WPFCounter.csproj`를 Visual Studio로 열기
2. NuGet 패키지 복원 (처음 빌드할 때 자동으로 됨)
3. Ctrl + F5로 실행

## 실행 화면

![실행 화면](screenshot.png)
