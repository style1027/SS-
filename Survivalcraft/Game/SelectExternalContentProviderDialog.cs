using System;
using System.Linq;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000343 RID: 835
	public class SelectExternalContentProviderDialog : ListSelectionDialog
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x000FC930 File Offset: 0x000FAB30
		public SelectExternalContentProviderDialog(string title, bool listingSupportRequired, Action<IExternalContentProvider> selectionHandler) : base(title, from p in ExternalContentManager.Providers
		where !listingSupportRequired || p.SupportsListing
		select p, 100f, delegate(object item)
		{
			IExternalContentProvider externalContentProvider = (IExternalContentProvider)item;
			XElement node = ContentManager.Get<XElement>("Widgets/SelectExternalContentProviderItem", null);
			ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(null, node, null);
			obj.Children.Find<LabelWidget>("SelectExternalContentProvider.Text", true).Text = externalContentProvider.DisplayName;
			obj.Children.Find<LabelWidget>("SelectExternalContentProvider.Details", true).Text = externalContentProvider.Description;
			return obj;
		}, delegate(object item)
		{
			selectionHandler((IExternalContentProvider)item);
		})
		{
			base.ContentSize = new Vector2(700f, base.ContentSize.Y);
		}
	}
}
