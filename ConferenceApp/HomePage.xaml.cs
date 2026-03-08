
namespace ConferenceApp;

public partial class HomePage : ContentPage
{
    private readonly LocalDBService _dbService;
    private int _editCustomerId;
	public HomePage(LocalDBService dbService)
	{
		InitializeComponent();
        _dbService = dbService;
        Task.Run(async() => Lv.ItemsSource = await _dbService.GetCustomers());
	}

    private async void saveButton_Clicked(object sender, EventArgs e)
    {
        if(_editCustomerId==0)
        {
            await _dbService.Create(new Customer
            {
                CustomerName = nameEntry.Text,
                Email = emailEntry.Text,
                Mobile = mobileEntry.Text
            });

        }
        else
        {
            await _dbService.Update(new Customer
            {
                Id = _editCustomerId,
                CustomerName = nameEntry.Text,
                Email = emailEntry.Text,
                Mobile = mobileEntry.Text

            } );
            _editCustomerId = 0;
        }
        nameEntry.Text = "";
        emailEntry.Text = "";
        mobileEntry.Text = "";
        Lv.ItemsSource = await _dbService.GetCustomers();
    }

    private async void Lv_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var customer = e.Item as Customer;
        var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");
        switch (action)
        {
            case "Edit":
                _editCustomerId = customer.Id;
                nameEntry.Text = customer.CustomerName;
                emailEntry.Text = customer.Email;
                mobileEntry.Text = customer.Mobile;
                break;
            case "Delete":
                await _dbService.Delete(customer);
                Lv.ItemsSource = await _dbService.GetCustomers();
                break;
        }

    }
}