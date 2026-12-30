using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class CacheItem<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public DateTime ExpirationTime { get; set; }

        public bool IsExpired
        {
            get { return DateTime.Now >= ExpirationTime; }
        }

        public CacheItem(TKey key, TValue value, DateTime expirationTime)
        {
            Key = key;
            Value = value;
            ExpirationTime = expirationTime;
        }
    }
}
