using System;
using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.DI
{
    public class ServiceLocator : MonoBehaviour
    {
        private static ServiceLocator _instance;
        private readonly Dictionary<Type, IService> _services = new();

        public static ServiceLocator Instance
        {
            get
            {
                if (_instance != null) return _instance;
                _instance = FindObjectOfType<ServiceLocator>();
                if (_instance != null) return _instance;

                var go = new GameObject("ServiceLocator");
                _instance = go.AddComponent<ServiceLocator>();

                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        public void RegisterService<T>(T service) where T : IService
        {
            _services[typeof(T)] = service;
        }

        public T GetService<T>() where T : IService
        {
            if (_services.ContainsKey(typeof(T))) return (T)_services[typeof(T)];
            return default;
        }

        public bool HasService<T>() where T : IService
        {
            return _services.ContainsKey(typeof(T));
        }
    }
}