using CommunityToolkit.Maui.Markup;
using Microsoft.Maui.Controls;

namespace Repro;

class CompanyCard : ContentView
{
	public CompanyCard()
	{
		Content = new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name);
	}
}

class CommentCard : ContentView
{
	public CommentCard()
	{
		Content = new Label().Bind(Label.TextProperty, static (CommentViewModel comment) => comment.Text);
	}
}
