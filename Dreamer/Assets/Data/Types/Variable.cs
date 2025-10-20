using System;
using UnityEditor.UI;
using UnityEngine;

namespace Data.Types
{
    public abstract class Variable<T> : ScriptableObject
    {
        public T value;
        
    }

    public abstract class Reference<T>
    {
        public bool useConstant = true;
        public T constantValue;
        public Variable<T> variable;

        public T Value => useConstant ? constantValue : variable.value;
    }
    
    [CreateAssetMenu]
    public class FloatVariable : Variable<float> { }
    [Serializable]
    public class FloatReference : Reference<float> { }
    
    [CreateAssetMenu]
    public class IntVariable : Variable<int> { }
    [Serializable]
    public class IntReference : Reference<int> { }
}