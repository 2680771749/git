using System;
using System.Collections.Generic;

namespace SurvivalEvolution.Core.ServiceLocator
{
    /// <summary>
    /// 服务接口标记
    /// </summary>
    public interface IService { }
    
    /// <summary>
    /// 服务定位器模式 - 全局服务管理
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, IService> services = new Dictionary<Type, IService>();
        private static readonly Dictionary<Type, object> serviceInstances = new Dictionary<Type, object>();
        private static readonly object lockObject = new object();
        
        /// <summary>
        /// 注册服务实例
        /// </summary>
        public static void Register<T>(T serviceInstance) where T : class, IService
        {
            lock (lockObject)
            {
                Type serviceType = typeof(T);
                
                if (services.ContainsKey(serviceType))
                {
                    UnityEngine.Debug.LogWarning($"服务 {serviceType.Name} 已注册，将被覆盖");
                    services[serviceType] = serviceInstance;
                }
                else
                {
                    services.Add(serviceType, serviceInstance);
                }
                
                // 同时存储到实例字典
                serviceInstances[serviceType] = serviceInstance;
            }
        }
        
        /// <summary>
        /// 获取服务实例
        /// </summary>
        public static T Get<T>() where T : class, IService
        {
            lock (lockObject)
            {
                Type serviceType = typeof(T);
                
                if (services.TryGetValue(serviceType, out IService service))
                {
                    return service as T;
                }
                
                throw new InvalidOperationException($"服务 {serviceType.Name} 未注册");
            }
        }
        
        /// <summary>
        /// 尝试获取服务实例
        /// </summary>
        public static bool TryGet<T>(out T serviceInstance) where T : class, IService
        {
            lock (lockObject)
            {
                Type serviceType = typeof(T);
                
                if (services.TryGetValue(serviceType, out IService service))
                {
                    serviceInstance = service as T;
                    return true;
                }
                
                serviceInstance = null;
                return false;
            }
        }
        
        /// <summary>
        /// 检查服务是否已注册
        /// </summary>
        public static bool IsRegistered<T>() where T : class, IService
        {
            lock (lockObject)
            {
                return services.ContainsKey(typeof(T));
            }
        }
        
        /// <summary>
        /// 注销服务
        /// </summary>
        public static void Unregister<T>() where T : class, IService
        {
            lock (lockObject)
            {
                Type serviceType = typeof(T);
                
                if (services.ContainsKey(serviceType))
                {
                    // 处理可销毁的服务
                    if (services[serviceType] is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }
                    
                    services.Remove(serviceType);
                    serviceInstances.Remove(serviceType);
                }
            }
        }
        
        /// <summary>
        /// 清空所有服务
        /// </summary>
        public static void ClearAll()
        {
            lock (lockObject)
            {
                foreach (var service in services.Values)
                {
                    if (service is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }
                }
                
                services.Clear();
                serviceInstances.Clear();
            }
        }
        
        /// <summary>
        /// 获取所有已注册的服务类型
        /// </summary>
        public static IEnumerable<Type> GetAllServiceTypes()
        {
            lock (lockObject)
            {
                return new List<Type>(services.Keys);
            }
        }
        
        /// <summary>
        /// 服务初始化扩展方法
        /// </summary>
        public static T Initialize<T>(this T service) where T : class, IService
        {
            Register(service);
            return service;
        }
    }
    
    /// <summary>
    /// 服务提供者基类
    /// </summary>
    public abstract class ServiceProvider<T> : IService where T : class, IService
    {
        protected ServiceProvider()
        {
            ServiceLocator.Register(this as T);
        }
        
        ~ServiceProvider()
        {
            ServiceLocator.Unregister<T>();
        }
    }
    
    /// <summary>
    /// 服务定位器异常
    /// </summary>
    public class ServiceLocatorException : Exception
    {
        public ServiceLocatorException(string message) : base(message) { }
        public ServiceLocatorException(string message, Exception inner) : base(message, inner) { }
    }
}