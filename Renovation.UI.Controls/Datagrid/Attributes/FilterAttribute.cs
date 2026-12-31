

using System.Collections;
using System.Linq.Expressions;

namespace Renovation.UI.Controls.Datagrid.Attributes
{
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
    public class FilterAttribute : Attribute
    {
        public OperatorEnum? Operator { get; }

        public OperatorEnum[]? operatorEnums { get; }

        public int Threshold { get; }

        public int[] Thresholds { get; }

        public FilterAttribute(OperatorEnum operatorType, int threshold)
        {
            Operator = operatorType;
            Threshold = threshold;
        }

        public FilterAttribute(OperatorEnum[] operators, int[] thresholds)
        {
            operatorEnums = operators;
            Thresholds = thresholds;
        }
    }

    public enum OperatorEnum
    {
        LessThan,
        GreaterThan,
        GreaterThanOrEqual,
        LessThanOrEqual,
        Equal
    }
}
