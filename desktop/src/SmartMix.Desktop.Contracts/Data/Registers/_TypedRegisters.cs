using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BSU.API.Data.Registers
{
    [DataContract]
    public abstract class RegisterBase<TValue>
    {
        protected RegisterBase()
            : this(string.Empty, default(TValue), UserPermissions.CreateReadOnly())
        {
        }

        protected RegisterBase(string name, TValue value)
            : this(name, value, UserPermissions.CreateReadOnly())
        {
        }

        protected RegisterBase(string name, TValue value, UserPermissions permissions)
        {
            Name = name;
            Value = value;
            Permissions = permissions;
        }

        /// <summary>Имя регистра</summary>
        [DataMember(IsRequired = true)]
        public string Name { get; set; }

        /// <summary>Значение регистра с беззнаковым целочисленным значением</summary>
        [DataMember(IsRequired = true)]
        public TValue Value { get; set; }

        /// <summary>Значение регистра с беззнаковым целочисленным значением</summary>
        [DataMember(IsRequired = true)]
        public UserPermissions Permissions { get; set; }

        /// <summary>Описание регистра</summary>
        [DataMember]
        public string Description { get; set; }
    }

    [DataContract]
    public class BoolRegister : RegisterBase<bool>, ICloneable<BoolRegister>
    {
        public BoolRegister(string name, bool value, UserPermissions permissions)
            : base(name, value, permissions)
        {
        }

        public BoolRegister(string name, bool value)
            : base(name, value)
        {
        }

        public BoolRegister()
        {
        }

        public BoolRegister Clone()
        {
            return new BoolRegister(Name, Value, Permissions.Clone()) { Description = Description };
        }
    }

    [DataContract]
    public class Int32Register : RegisterBase<int>, ICloneable<Int32Register>
    {
        public Int32Register(string name, int value, UserPermissions permissions)
            : base(name, value, permissions)
        {
        }

        public Int32Register(string name, int value)
            : base(name, value)
        {
        }

        public Int32Register()
        {
        }

        public Int32Register Clone()
        {
            return new Int32Register(Name, Value, Permissions.Clone()) { Description = Description };
        }
    }

    [DataContract]
    public class UInt32Register : RegisterBase<uint>, ICloneable<UInt32Register>
    {
        public UInt32Register(string name, uint value, UserPermissions permissions)
            : base(name, value, permissions)
        {
        }

        public UInt32Register(string name, uint value)
            : base(name, value)
        {
        }

        public UInt32Register()
        {
        }

        public UInt32Register Clone()
        {
            return new UInt32Register(Name, Value, Permissions.Clone()) { Description = Description };
        }
    }

    [DataContract]
    public class FloatRegister : RegisterBase<float>, ICloneable<FloatRegister>
    {
        public FloatRegister(string name, float value, UserPermissions permissions)
            : base(name, value, permissions)
        {
        }

        public FloatRegister(string name, float value)
            : base(name, value)
        {
        }

        public FloatRegister()
        {
        }

        public FloatRegister Clone()
        {
            return new FloatRegister(Name, Value, Permissions.Clone()) { Description = Description };
        }
    }

    [DataContract]
    public class ArrayRegister : RegisterBase<ushort[]>, ICloneable<ArrayRegister>
    {
        public ArrayRegister(string name, ushort[] value, UserPermissions permissions)
            : base(name, value, permissions)
        {
            BitNumber = new List<int>();
            BitValue = new List<bool>();
        }

        public ArrayRegister(string name, ushort[] value)
            : base(name, value)
        {
            BitNumber = new List<int>();
            BitValue = new List<bool>();
        }

        public ArrayRegister()
            : this(string.Empty, null)
        {
            BitNumber = new List<int>();
            BitValue = new List<bool>();
        }

        [DataMember(IsRequired = true)]
        public List<int> BitNumber { get; set; }



        [DataMember(IsRequired = true)]
        public List<bool> BitValue { get; set; }


        public bool GetBoolValue(int bitNumber)
        {
            int regNumber = bitNumber / 16;
            int bitinReg = bitNumber % 16 - 1;

            if (bitinReg < 0)
            {
                regNumber--;
                bitinReg = 15;
            }

            return ((base.Value[regNumber] & (1 << bitinReg)) > 0);
        }

        public void SetBoolValue(int bitNumber, bool value)
        {
            BitNumber.Add(bitNumber);
            BitValue.Add(value);

            int regNumber = bitNumber / 16;
            int bitinReg = bitNumber % 16 - 1;

            if (bitinReg < 0)
            {
                regNumber--;
                bitinReg = 15;
            }

            ushort val = Value[regNumber];

            if (value)
            {
                val = (ushort)(val | (1 << bitinReg));
            }
            else
            {
                val = (ushort)(val & ~(1 << bitinReg));
            }
            Value[regNumber] = val;
        }

        public ArrayRegister Clone()
        {
            return new ArrayRegister(Name, Value, Permissions.Clone()) { Description = Description };
        }
    }
}
