using System;
using UnityEngine;

namespace Systems.Persistence
{
    [Serializable]
    public class SerializableGuid : IEquatable<SerializableGuid>
    {
        [SerializeField] private string value;

        private SerializableGuid(string value)
        {
            this.value = value;
        }

        public static SerializableGuid NewGuid()
        {
            return new SerializableGuid(Guid.NewGuid().ToString());
        }

        public static SerializableGuid Empty()
        {
            return new SerializableGuid(Guid.Empty.ToString());
        }

        public override string ToString()
        {
            return value;
        }

        public bool Equals(SerializableGuid other)
        {
            if (other == null) return false;
            return string.Equals(value, other.value);
        }

        public override bool Equals(object obj)
        {
            if (obj is SerializableGuid other)
            {
                return Equals(other);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return value?.GetHashCode() ?? 0;
        }

        public static bool operator ==(SerializableGuid left, SerializableGuid right)
        {
            if (left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(SerializableGuid left, SerializableGuid right)
        {
            return !(left == right);
        }

        public static implicit operator string(SerializableGuid guid)
        {
            return guid.value;
        }

        public static explicit operator SerializableGuid(string value)
        {
            return new SerializableGuid(value);
        }
    }
}
