using System.Collections.ObjectModel;
using MauiRetrieveData.Model;
using MauiRetrieveData.DataAccess;
using System.Security.Cryptography.X509Certificates;

namespace MauiRetrieveData
{
    public partial class MainPage : ContentPage
    {
        ItemData itemData;
        public ObservableCollection<Item> Items { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();
            itemData = new ItemData();
            BindingContext = this;
            UpdateItemList();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtItemId.Text))
            {
                await DisplayAlert("Error", "Item ID cannot be empty.", "OK");
                return;
            }

            if(string.IsNullOrEmpty(txtItemName.Text))
            {
                await DisplayAlert("Error", "Item Name cannot be empty.", "OK");
                return;
            }

            if(string.IsNullOrEmpty(txtItemDesc.Text))
            {
                await DisplayAlert("Error", "Item Description cannot be empty.", "OK");
                return;
            }

            var item = new Item
            {
                ItemID = txtItemId.Text,
                Name = txtItemName.Text,
                Description = txtItemDesc.Text
            };

            await itemData.SaveItemAsync(item);
            UpdateItemList();
        }

        private async void UpdateItemList()
        {
            var items = await itemData.GetItemsAsync();
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(item);
            }
        }
    }
}
