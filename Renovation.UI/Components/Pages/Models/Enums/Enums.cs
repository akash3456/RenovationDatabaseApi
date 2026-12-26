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
        [Filter([50,100], [OperatorEnum.GreaterThan, OperatorEnum.LessThanOrEqual])]        
        FiftyToUnder100,

        [Description("£100.00 - £500.00")]
        [Filter([100,500],[OperatorEnum.GreaterThan,OperatorEnum.LessThanOrEqual])]
        HundredToUnder500
    }

    public enum ModalSize
    {
        Small,
        Default,
        Large,
        ExtraLarge
    }

    public enum PaymentType
    {
        [Description("Material")]
        Material,
        [Description("Labour")]
        Labour
    }
}
