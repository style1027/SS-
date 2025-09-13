using System;
using System.Linq;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000344 RID: 836
	public class SelectExternalContentTypeDialog : ListSelectionDialog
	{
		// Token: 0x06001B71 RID: 7025 RVA: 0x000FC9C0 File Offset: 0x000FABC0
		public SelectExternalContentTypeDialog(string title, Action<ExternalContentType> selectionHandler) : base(title, from v in EnumUtils.GetEnumValues(typeof(ExternalContentType))
		where ExternalContentManager.IsEntryTypeDownloadSupported((ExternalContentType)v)
		select v, 64f, delegate(object item)
		{
			ExternalContentType type = (ExternalContentType)item;
			XElement node = ContentManager.Get<XElement>("Widgets/SelectExternalContentTypeItem", null);
			ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(null, node, null);
			obj.Children.Find<RectangleWidget>("SelectExternalContentType.Icon", true).Subtexture = ExternalContentManager.GetEntryTypeIcon(type);
			obj.Children.Find<LabelWidget>("SelectExternalContentType.Text", true).Text = ExternalContentManager.GetEntryTypeDescription(type);
			return obj;
		}, delegate(object item)
		{
			selectionHandler((ExternalContentType)item);
		})
		{
		}
	}
}
