using CommunityToolkit.Maui.Markup;
using Microsoft.Maui.Controls;

namespace Repro;

// Every page here gives a card a BindingContext its getter can't read

class PersonPage : ContentPage
{
	public PersonPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new CompanyCard();
	}
}

class LambdaRowsPage : ContentPage
{
	public LambdaRowsPage(PersonViewModel person)
	{
		Content = new VerticalStackLayout()
			.ItemsSource(person.Stories)
			.ItemTemplate(new DataTemplate(() => new CommentCard()));
	}
}

class TypeofRowsPage : ContentPage
{
	public TypeofRowsPage(PersonViewModel person)
	{
		Content = new VerticalStackLayout()
			.ItemsSource(person.Stories)
			.ItemTemplate(new DataTemplate(typeof(CommentCard)));
	}
}
