using Imui.Controls;
using Imui.Core;

namespace ZeepSDK.Soap.Controls
{
    internal class SOAPButton : SOAPControl
    {
        private string label;

        public SOAPButton(
            string windowId,
            string controlId,
            string label,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.label = label;
        }

        protected override void DrawControl(ImGui gui)
        {
            if (gui.Button(label, ResolveSize(gui)))
            {
                events.Emit(new SOAPEvent(
                    windowId,
                    ControlId,
                    SOAPEventType.Click,
                    null));
            }
        }
    }
}
