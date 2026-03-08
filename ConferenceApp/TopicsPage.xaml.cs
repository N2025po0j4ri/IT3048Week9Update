namespace ConferenceApp;

public partial class TopicsPage : ContentPage
{
    public List<DayGroup> Topics = new List<DayGroup>();
    public TopicsPage()
	{
		InitializeComponent();
        Topics.Add(new DayGroup("Day 1", new List<Topic>
        {
            new Topic(){ Name="Artificial Intelligence",Speakers="John Paul",ImageName="ai.png",Detail="Gen AI"},
            new Topic(){ Name="Image AI",Speakers="Guru V",ImageName="ai.png",Detail="Image AI"},
        }));
        Topics.Add(new DayGroup("Day 2", new List<Topic>
        {
            new Topic(){ Name="Artificial Intelligence",Speakers="John Paul",ImageName="ai.png",Detail="Gen AI"},
            new Topic(){ Name="Data Analysis",Speakers="Data Guru",ImageName="dataanalysis.png",Detail="Advanced Data analytics"},
        }));
        LvTopics.ItemsSource = Topics;
    }

    private void editButton_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn )
        {
            // Navigate to edit page or show popup
           // DisplayAlert("Edit Topic", $"You clicked Edit", "OK");
            Navigation.PushAsync(new HomePage(new LocalDBService()));
            // Example navigation:
            // await Navigation.PushAsync(new EditTopicPage(topic));
        }
    }

    private void LvTopic_SelectionChangedd(object sender, SelectionChangedEventArgs e)
    {
      var selectedItem = e.CurrentSelection.FirstOrDefault() as Topic;
      if (selectedItem == null) return;
      Navigation.PushAsync(new TopicDetailPage(selectedItem));
     ((CollectionView)sender).SelectedItem = null;
    }
}