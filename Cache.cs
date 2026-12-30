using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private List<CacheItem<TKey, TValue>> items = new();

        public void Add(TKey key, TValue value, int expirationInSeconds)
        {
            Remove(key);
            DateTime expirationTime = DateTime.Now.AddSeconds(expirationInSeconds);
            items.Add(new CacheItem<TKey, TValue>(key, value, expirationTime));
        }

        public TValue? Get(TKey key)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Key.Equals(key))
                {
                    if (items[i].IsExpired)
                    {
                        items.RemoveAt(i);
                        return default(TValue);
                    }

                    return items[i].Value;
                }
            }

            return default(TValue);
        }

        public bool Remove(TKey key)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Key.Equals(key))
                {
                    items.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public bool Contains(TKey key)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Key.Equals(key))
                {
                    if (items[i].IsExpired)
                    {
                        items.RemoveAt(i);
                        return false;
                    }

                    return true;
                }
            }

            return false;
        }
    }
}
