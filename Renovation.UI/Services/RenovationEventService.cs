using Dapr.Client;
using Renovation.UI.Components.Pages.Models;

namespace Renovation.UI.Services
{
    public class RenovationEventService
    {
        private Action<ItemAddedEvent>? _itemAdded;
        private Action<ItemPaymentRequestedEvent>? _itemPaymentRequested;
        private Action<LabourJobFullyPaidRequestedEvent>? _labourPaidRequested;
        private Action<MaterialItemFullyPaidRequestedEvent?>? _materialItemFullyPaidRequested;
        private Action<ContractCreatedRequestedEvent?>? _contractCreatedRequested;

        public event Action<ItemAddedEvent> ItemAdded
        {
            add => _itemAdded += value;
            remove => _itemAdded -= value;
        }

        public event Action<ContractCreatedRequestedEvent?>? ContractCreated
        {
            add => _contractCreatedRequested += value;
            remove => _contractCreatedRequested -= value;
        }

        public event Action<ItemPaymentRequestedEvent> ItemPaymentRequested
        {
            add => _itemPaymentRequested += value;
            remove => _itemPaymentRequested -= value;
        }

        public event Action<LabourJobFullyPaidRequestedEvent> LabourPaidRequestedEvent
        {
            add => _labourPaidRequested += value;
            remove => _labourPaidRequested -= value;
        }

        public event Action<MaterialItemFullyPaidRequestedEvent> MaterialPaidRequestedEvent
        {
            add => _materialItemFullyPaidRequested += value;
            remove => _materialItemFullyPaidRequested -= value;
        }

        public void Publish(ItemPaymentRequestedEvent evt)
        {
            var handlers = _itemPaymentRequested;
            if (handlers is null) return;
            handlers.Invoke(evt);
            _itemPaymentRequested = null;
        }

        public void Publish(LabourJobFullyPaidRequestedEvent evt)
        {
            var handlers = _labourPaidRequested;
            if (handlers is null) return;
            handlers.Invoke(evt);
            _labourPaidRequested = null;
        }

        public void Publish(MaterialItemFullyPaidRequestedEvent evt) 
        {         
            var handlers = _materialItemFullyPaidRequested;
            if (handlers is null) return;
            handlers.Invoke(evt);
            _materialItemFullyPaidRequested = null;
        }

        public void Publish(ContractCreatedRequestedEvent evt) 
        {        
            var handlers = _contractCreatedRequested;
            if (handlers is null) return;
            handlers.Invoke(evt);
            _contractCreatedRequested = null;
        }

        public void Publish(ItemAddedEvent evt)
        {
            var handlers = _itemAdded;
            if (handlers is null) return;

            handlers.Invoke(evt);
            _itemAdded = null;
        }
    }
}
