using Liczniki_MP22.Models;
using Liczniki_MP22.ViewModels;

namespace Liczniki_MP22.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _vm;

        private CounterModel? GetItem(object sender)
        {
            return (sender as BindableObject)?.BindingContext as CounterModel;
        }

        private void ReplaceItem(CounterModel item, Action<CounterModel> mutate)
        {
            if (BindingContext is not MainViewModel vm || item is null) return;

            var idx = vm.Counters.IndexOf(item);
            if (idx < 0) return;

            var copy = item.Clone();
            mutate(copy);
            vm.Counters[idx] = copy; 

            _vm.Save();
        }

        private void OnIncrementClicked(object sender, EventArgs e)
        {
            var item = GetItem(sender);
            if (item is null) return;
            ReplaceItem(item, c => c.Value++);
        }

        private void OnDecrementClicked(object sender, EventArgs e)
        {
            var item = GetItem(sender);
            if (item is null) return;
            ReplaceItem(item, c => c.Value--);

        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            var item = GetItem(sender);
            if (item is null) return;
            ReplaceItem(item, c => c.Value = c.InitialValue);
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (BindingContext is not MainViewModel vm) return;
            var item = GetItem(sender);
            if (item is null) return;

            if (vm.Counters.Remove(item))
            {
                vm.Save();
            }
        }
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _vm.Load();
        }
    }
}