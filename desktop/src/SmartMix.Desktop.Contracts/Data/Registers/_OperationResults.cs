using System.Diagnostics;
using System.Runtime.Serialization;

namespace BSU.API.Data.Registers
{
    /// <summary>Результат операции содержащий регистры типа RegistersData</summary>
    [DataContract]
    public class RegistersDataOperationResult : BaseOperationResult<RegistersData>
    {
        public RegistersDataOperationResult(RegistersData registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа bool</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class BoolOperationResult : BaseOperationResult<BoolRegister>
    {
        public BoolOperationResult(BoolRegister registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа Int32</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class Int32OperationResult : BaseOperationResult<Int32Register>
    {
        public Int32OperationResult(Int32Register registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа UInt32</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class UInt32OperationResult : BaseOperationResult<UInt32Register>
    {
        public UInt32OperationResult(UInt32Register registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа Float</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class FloatOperationResult : BaseOperationResult<FloatRegister>
    {
        public FloatOperationResult(FloatRegister registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа Array</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class ArrayOperationResult : BaseOperationResult<ArrayRegister>
    {
        public ArrayOperationResult(ArrayRegister registers, string exceptionMessage = "")
            : base(registers, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий регистры типа Float</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class WriteOperationResult : BaseOperationResult<bool>
    {
        public WriteOperationResult(bool result, string exceptionMessage = "")
            : base(result, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий текст</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class TextOperationResult : BaseOperationResult<string>
    {
        public TextOperationResult(string result, string exceptionMessage = "")
            : base(result, exceptionMessage)
        {
        }
    }

    /// <summary>Результат операции содержащий набор калибровок</summary>
    [DebuggerDisplay("Data = {Data.ToString()} Value = {Value.ToString()}")]
    [DataContract]
    public class CalibPairsOperationResult : BaseOperationResult<CalibPairsSet>
    {
        public CalibPairsOperationResult(CalibPairsSet result, string exceptionMessage = "")
            : base(result, exceptionMessage)
        {
        }
    }
}
