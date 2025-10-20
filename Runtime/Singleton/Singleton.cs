// ------------------------------------------------------------------------------
//  File: Singleton.cs
//  Author: Ran
//  Description: Generic MonoBehaviour-based Singleton pattern for Unity.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

using System;
using UnityEngine;

namespace ran.utilities
{
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T instance;
        public static T Instance
        {
            get
            {
                if (instance != null) return instance;
                throw new Exception($"Instance is null! You might've forgotten to call base.Awake() in {typeof(T)}");
            }
        }

        public static bool IsInstanceExists => instance != null;

        protected virtual void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this as T;
        }
    }
}
