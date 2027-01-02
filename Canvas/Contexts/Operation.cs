using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Excubo.Blazor.Canvas.Contexts
{
    internal enum OperationType
    {
        Set,
        Invocation,
        Complex,
        GradientOrPattern,
    }
    internal class Operation
    {
        public string T => Type switch
        {
            OperationType.Set => "S",
            OperationType.Invocation => "I",
            OperationType.Complex => "C",
            OperationType.GradientOrPattern => "G",
            _ => throw new ArgumentException("Impossible situation. The OperationType cannot exist!")
        };
        public string I => Identifier;
        public object V => Value;
        public object O1 => Object1;
        public object O2 => Object2;
        // Bulk operation
        public bool B { get; set; }
        [JsonIgnore]
        internal OperationType Type { get; set; }
        [JsonIgnore]
        internal string Identifier { get; set; }
        [JsonIgnore]
        internal object Value { get; set; }
        [JsonIgnore]
        internal object Object1 { get; set; }
        [JsonIgnore]
        internal object Object2 { get; set; }
    }
    internal static class OperationListExtension
    {
        public static IEnumerable<Operation> Optimize(this List<Operation> operations)
        {
            Operation current = null;
            foreach (var operation in operations)
            {
                if (current == null)
                {
                    current = operation;
                    continue;
                }
                if (current.Type != operation.Type || current.Identifier != operation.Identifier)
                {
                    yield return current;
                    current = operation;
                    continue;
                }
                if (current.Type is OperationType.Set or OperationType.GradientOrPattern)
                {
                    current = operation;
                }
                else if (current.B)
                {
                    (current.Value as List<object>)?.Add(operation.Value);
                    (current.Object1 as List<object>)?.Add(operation.Object1);
                    (current.Object2 as List<object>)?.Add(operation.Object2);
                }
                else
                {
                    current = new Operation
                    {
                        Type = current.Type,
                        Identifier = current.Identifier,
                        B = true,
                        Value = new List<object> { current.Value, operation.Value },
                        Object1 = new List<object> { current.Object1, operation.Object1 },
                        Object2 = new List<object> { current.Object2, operation.Object2 }
                    };
                }
            }
            if (current != null)
            {
                yield return current;
            }
        }
    }
}