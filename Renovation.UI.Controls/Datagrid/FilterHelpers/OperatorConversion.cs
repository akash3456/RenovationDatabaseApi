using Renovation.UI.Controls.Datagrid.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Renovation.UI.Controls.Datagrid.FilterHelpers
{
    public static class OperatorConversion
    {
        public static ExpressionType GetExpressionType(OperatorEnum operatorType)
        {
            ExpressionType expressionType = operatorType switch
            {
                OperatorEnum.LessThan => ExpressionType.LessThan,
                OperatorEnum.GreaterThan => ExpressionType.GreaterThan,
                OperatorEnum.GreaterThanOrEqual => ExpressionType.GreaterThanOrEqual,
                OperatorEnum.LessThanOrEqual => ExpressionType.LessThanOrEqual,
                OperatorEnum.Equal => ExpressionType.Equal,
                _ => throw new NotImplementedException()
            };
            return expressionType;
        }
    }
}
