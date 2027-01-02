using Renovation.UI.Controls.Datagrid.Attributes;
using System.ComponentModel;

namespace Renovation.UI.Components.Pages.Models.Enums
{
    public enum RoomType
    {
        Bathroom, 
        MasterBedroom,
        SecondaryBedroom,
        ThirdBedroom,
        Kitchen,
        LivingRoom,
        Porch,
        Garden
    }

    public enum PaidStatus
    {
        All,
        Paid,
        Unpaid
    }

    public enum CostFilters
    {
        [Description("< £50.00")]
        [Filter(OperatorEnum.LessThan,50)]
        LessThan50,

        [Description("£50.00 - £100.00")]
        [Filter([OperatorEnum.GreaterThan, OperatorEnum.LessThanOrEqual], [50,100])]        
        FiftyToUnder100,

        [Description("£100.00 - £500.00")]
        [Filter([OperatorEnum.GreaterThan, OperatorEnum.LessThanOrEqual], [100,500])]
        HundredToUnder500
    }

    public enum ModalSize
    {
        Small,
        Default,
        Large,
        ExtraLarge
    }

    public enum ContractType
    {
        WindowsAndDoors = 1,
        WindowsOnly = 2,
        HomeAppliance = 3
    }

    public enum PaymentType
    {
        [Description("Material")]
        Material,
        [Description("Labour")]
        Labour,
        [Description("Contract")]
        Contract
    }
}
