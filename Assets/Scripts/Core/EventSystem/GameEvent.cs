using System;
using System.Collections.Generic;

namespace SurvivalEvolution.Core.EventSystem
{
    /// <summary>
    /// 游戏事件基类，所有游戏事件的抽象基类
    /// </summary>
    public abstract class GameEvent
    {
        /// <summary>
        /// 事件类型标识
        /// </summary>
        public abstract string EventType { get; }
        
        /// <summary>
        /// 事件发送者
        /// </summary>
        public object Sender { get; internal set; }
        
        /// <summary>
        /// 事件数据
        /// </summary>
        public object Data { get; internal set; }
        
        /// <summary>
        /// 事件时间戳
        /// </summary>
        public DateTime Timestamp { get; protected set; }
        
        protected GameEvent(object sender = null, object data = null)
        {
            Sender = sender;
            Data = data;
            Timestamp = DateTime.Now;
        }
    }
    
    /// <summary>
    /// 事件处理器委托
    /// </summary>
    public delegate void EventHandler<TEvent>(TEvent gameEvent) where TEvent : GameEvent;
    
    /// <summary>
    /// 游戏事件系统 - 全局事件管理
    /// </summary>
    public static class EventManager
    {
        private static readonly Dictionary<Type, List<Delegate>> eventHandlers = new Dictionary<Type, List<Delegate>>();
        private static readonly object lockObject = new object();
        
        /// <summary>
        /// 订阅事件
        /// </summary>
        public static void Subscribe<TEvent>(EventHandler<TEvent> handler) where TEvent : GameEvent
        {
            lock (lockObject)
            {
                Type eventType = typeof(TEvent);
                if (!eventHandlers.ContainsKey(eventType))
                {
                    eventHandlers[eventType] = new List<Delegate>();
                }
                
                eventHandlers[eventType].Add(handler);
            }
        }
        
        /// <summary>
        /// 取消订阅事件
        /// </summary>
        public static void Unsubscribe<TEvent>(EventHandler<TEvent> handler) where TEvent : GameEvent
        {
            lock (lockObject)
            {
                Type eventType = typeof(TEvent);
                if (eventHandlers.ContainsKey(eventType))
                {
                    eventHandlers[eventType].Remove(handler);
                    
                    if (eventHandlers[eventType].Count == 0)
                    {
                        eventHandlers.Remove(eventType);
                    }
                }
            }
        }
        
        /// <summary>
        /// 发布事件
        /// </summary>
        public static void Publish<TEvent>(TEvent gameEvent) where TEvent : GameEvent
        {
            List<Delegate> handlers;
            lock (lockObject)
            {
                Type eventType = typeof(TEvent);
                if (!eventHandlers.ContainsKey(eventType))
                {
                    return;
                }
                
                handlers = new List<Delegate>(eventHandlers[eventType]);
            }
            
            // 在锁外调用处理器，避免死锁
            foreach (var handler in handlers)
            {
                try
                {
                    ((EventHandler<TEvent>)handler)(gameEvent);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"事件处理错误: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// 清空所有事件订阅
        /// </summary>
        public static void ClearAllSubscriptions()
        {
            lock (lockObject)
            {
                eventHandlers.Clear();
            }
        }
        
        /// <summary>
        /// 获取事件订阅数量
        /// </summary>
        public static int GetSubscriptionCount<TEvent>() where TEvent : GameEvent
        {
            lock (lockObject)
            {
                Type eventType = typeof(TEvent);
                return eventHandlers.ContainsKey(eventType) ? eventHandlers[eventType].Count : 0;
            }
        }
    }
    
    /// <summary>
    /// 事件扩展方法
    /// </summary>
    public static class EventExtensions
    {
        /// <summary>
        /// 安全发布事件（空值检查）
        /// </summary>
        public static void SafePublish<TEvent>(this TEvent gameEvent) where TEvent : GameEvent
        {
            if (gameEvent != null)
            {
                EventManager.Publish(gameEvent);
            }
        }
        
        /// <summary>
        /// 创建并发布事件
        /// </summary>
        public static TEvent CreateAndPublish<TEvent>(object sender = null, object data = null) where TEvent : GameEvent, new()
        {
            var gameEvent = new TEvent();
            // 使用反射设置受保护的属性
            typeof(GameEvent).GetProperty("Sender")?.SetValue(gameEvent, sender);
            typeof(GameEvent).GetProperty("Data")?.SetValue(gameEvent, data);
            EventManager.Publish(gameEvent);
            return gameEvent;
        }
    }
}