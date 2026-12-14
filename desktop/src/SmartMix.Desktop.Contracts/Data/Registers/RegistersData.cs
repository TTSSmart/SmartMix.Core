using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace BSU.API.Data.Registers
{
    /// <summary>Содержит разнотипные массивы регистров</summary>
    [DataContract]
    public class RegistersData : ICloneable<RegistersData>
    {
        public RegistersData()
        {
            BoolRegisters = new Dictionary<string, BoolRegister>();
            Int32Registers = new Dictionary<string, Int32Register>();
            UInt32Registers = new Dictionary<string, UInt32Register>();
            FloatRegisters = new Dictionary<string, FloatRegister>();
            ArrayRegisters = new Dictionary<string, ArrayRegister>();
        }

        [DataMember(IsRequired = true)]
        public Dictionary<string, BoolRegister> BoolRegisters { get; set; }

        [DataMember(IsRequired = true)]
        public Dictionary<string, Int32Register> Int32Registers { get; set; }

        [DataMember(IsRequired = true)]
        public Dictionary<string, UInt32Register> UInt32Registers { get; set; }

        [DataMember(IsRequired = true)]
        public Dictionary<string, FloatRegister> FloatRegisters { get; set; }

        [DataMember(IsRequired = true)]
        public Dictionary<string, ArrayRegister> ArrayRegisters { get; set; }


        /// <summary>
        /// Обновить значения словарей регистров.
        /// </summary>
        /// <param name="regs">Новые значения</param>
        public void Update(RegistersData regs) => this.UpdateRegs(regs);
        /// <summary>
        /// Клонирование регистров
        /// </summary>
        /// <returns></returns>
        public RegistersData Clone() => this.CloneRegisters();
        
    }

    /// <summary>
    /// Методы расширения для работы с <see cref="RegistersData"/>
    /// </summary>
    public static class RegistersDataExtensions
    {
        #region Set
        /// <summary>
        /// Добавить BoolRegister.
        /// Если уже был добавлен то обновление значения
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="boolRegister">регистр <see cref="BoolRegister"/></param>
        public static void AddOrUpdate(this RegistersData obj, BoolRegister boolRegister)
        {
            if (obj.BoolRegisters.ContainsKey(boolRegister.Name))
                obj.BoolRegisters[boolRegister.Name].Value = boolRegister.Value;
            else
                obj.BoolRegisters.Add(boolRegister.Name, boolRegister);
        }

        /// <summary>
        /// Добавить Int32Register.
        /// Если уже был добавлен то обновление значения
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="int32Register">регистр <see cref="Int32Register"/></param>
        public static void AddOrUpdate(this RegistersData obj, Int32Register int32Register)
        {
            if (obj.Int32Registers.ContainsKey(int32Register.Name))
                obj.Int32Registers[int32Register.Name].Value = int32Register.Value;
            else
                obj.Int32Registers.Add(int32Register.Name, int32Register);
        }

        /// <summary>
        /// Добавить UInt32Register.
        /// Если уже был добавлен то обновление значения
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="uInt32Register">регистр <see cref="UInt32Register"/></param>
        public static void AddOrUpdate(this RegistersData obj, UInt32Register uInt32Register)
        {
            if (obj.UInt32Registers.ContainsKey(uInt32Register.Name))
                obj.UInt32Registers[uInt32Register.Name].Value = uInt32Register.Value;
            else
                obj.UInt32Registers.Add(uInt32Register.Name, uInt32Register);
        }

        /// <summary>
        /// Добавить FloatRegister.
        /// Если уже был добавлен то обновление значения
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="floatRegister">регистр <see cref="FloatRegister"/></param>
        public static void AddOrUpdate(this RegistersData obj, FloatRegister floatRegister)
        {
            if (obj.FloatRegisters.ContainsKey(floatRegister.Name))
                obj.FloatRegisters[floatRegister.Name].Value = floatRegister.Value;
            else
                obj.FloatRegisters.Add(floatRegister.Name, floatRegister);
        }

        /// <summary>
        /// Добавить ArrayRegister.
        /// Если уже был добавлен то обновление значения
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="arrayRegister">регистр <see cref="ArrayRegister"/></param>
        public static void AddOrUpdate(this RegistersData obj, ArrayRegister arrayRegister)
        {
            if (obj.ArrayRegisters.ContainsKey(arrayRegister.Name))
                obj.ArrayRegisters[arrayRegister.Name].Value = arrayRegister.Value;
            else
                obj.ArrayRegisters.Add(arrayRegister.Name, arrayRegister);
        }
        #endregion

        #region Get
        /// <summary>
        /// Получить BoolRegister по имени
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="registerName"></param>
        /// <exception cref="ArgumentException">Регистр не найден</exception>
        public static BoolRegister GetBoolRegister(this RegistersData obj, string registerName)
            => registerName.GetRegister<BoolRegister, bool>(obj.BoolRegisters);

        /// <summary>
        /// Получить Int32Register по имени
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="registerName"></param>
        /// <exception cref="ArgumentException">Регистр не найден</exception>
        public static Int32Register GetInt32Register(this RegistersData obj, string registerName)
            => registerName.GetRegister<Int32Register, int>(obj.Int32Registers);

        /// <summary>
        /// Получить UInt32Register по имени
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="registerName"></param>
        /// <exception cref="ArgumentException">Регистр не найден</exception>
        public static UInt32Register GetUInt32Register(this RegistersData obj, string registerName)
            => registerName.GetRegister<UInt32Register, uint>(obj.UInt32Registers);

        /// <summary>
        /// Получить FloatRegister по имени
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="registerName"></param>
        /// <exception cref="ArgumentException">Регистр не найден</exception>
        public static FloatRegister GetFloatRegister(this RegistersData obj, string registerName)
            => registerName.GetRegister<FloatRegister, float>(obj.FloatRegisters);

        /// <summary>
        /// Получить ArrayRegister по имени
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="registerName"></param>
        /// <exception cref="ArgumentException">Регистр не найден</exception>
        public static ArrayRegister GetArrayRegister(this RegistersData obj, string registerName)
            => registerName.GetRegister(obj.ArrayRegisters, () => new ushort[byte.MaxValue]);

        #endregion

        /// <summary>
        /// Обновить значения словарей регистров.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="regs">Новые значения</param>
        public static void UpdateRegs(this RegistersData obj, RegistersData regs)
        {
            foreach (KeyValuePair<string, BoolRegister> newRegister in regs.BoolRegisters)
            {
                obj.BoolRegisters[newRegister.Key] = newRegister.Value;
            }

            foreach (KeyValuePair<string, Int32Register> newRegister in regs.Int32Registers)
            {
                obj.Int32Registers[newRegister.Key] = newRegister.Value;
            }

            foreach (KeyValuePair<string, UInt32Register> newRegister in regs.UInt32Registers)
            {
                obj.UInt32Registers[newRegister.Key] = newRegister.Value;
            }

            foreach (KeyValuePair<string, FloatRegister> newRegister in regs.FloatRegisters)
            {
                obj.FloatRegisters[newRegister.Key] = newRegister.Value;
            }

            foreach (KeyValuePair<string, ArrayRegister> newRegister in regs.ArrayRegisters)
            {
                obj.ArrayRegisters[newRegister.Key] = newRegister.Value;
            }
        }

        /// <summary>
        /// Клонирование регистров
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static RegistersData CloneRegisters(this RegistersData obj)
        {
            var registers = new RegistersData();

            foreach (KeyValuePair<string, BoolRegister> pair in obj.BoolRegisters)
            {
                registers.BoolRegisters.Add(pair.Key, pair.Value.Clone());
            }

            foreach (KeyValuePair<string, UInt32Register> pair in obj.UInt32Registers)
            {
                registers.UInt32Registers.Add(pair.Key, pair.Value.Clone());
            }

            foreach (KeyValuePair<string, Int32Register> pair in obj.Int32Registers)
            {
                registers.Int32Registers.Add(pair.Key, pair.Value.Clone());
            }

            foreach (KeyValuePair<string, FloatRegister> pair in obj.FloatRegisters)
            {
                registers.FloatRegisters.Add(pair.Key, pair.Value.Clone());
            }

            foreach (KeyValuePair<string, ArrayRegister> pair in obj.ArrayRegisters)
            {
                registers.ArrayRegisters.Add(pair.Key, pair.Value.Clone());
            }

            return registers;
        }

        #region Методы Clean code
        /// <summary>
        /// Вытаскивает регистр из словаря или создает заглушку
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="K"></typeparam>
        /// <param name="registerName"></param>
        /// <param name="registers"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        private static T GetRegister<T, K>(this string registerName, Dictionary<string, T> registers, Func<K> func = null) where T : RegisterBase<K>, new()
        {
            if (registers.TryGetValue(registerName, out T value))
            {
                return value;
            }
            Debug.WriteLine(string.Format("Регистр {0} в {1} не найден", registerName, typeof(T)));
            T mock = func == null ? CreateRegister<T, K>(registerName) : CreateRegister<T, K>(registerName, func);
            AddOrUpdate<T, K>(mock, registers);
            return mock;
        }

        private static T CreateRegister<T, K>(string registerName) where T : RegisterBase<K>, new()
            => new T() { Name = registerName, Value = default(K) };     // Имя регистра скорее всего должно быть иммутабельным, но в данной архитектуре можно и так

        private static T CreateRegister<T, K>(string registerName, Func<K> func) where T : RegisterBase<K>, new()
            => new T() { Name = registerName, Value = func() };     // Имя регистра скорее всего должно быть иммутабельным, но в данной архитектуре можно и так


        private static void AddOrUpdate<T, K>(T regItem, Dictionary<string, T> registers) where T : RegisterBase<K>
        {
            if (registers.TryGetValue(regItem.Name, out T value))
            {
                value.Value = regItem.Value;
            }
            else
            {
                registers.Add(regItem.Name, regItem);
            }
        }
        #endregion
    }
}