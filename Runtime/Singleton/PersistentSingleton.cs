// ------------------------------------------------------------------------------
//  File: PersistentSingleton.cs
//  Author: Ran
//  Description: Persistent MonoBehaviour-based Singleton pattern for Unity.
//  Created: 2025
//  
//  Copyright (c) 2025 Ran.
//  This script is part of the ran.utilities namespace.
//  Permission is granted to use, modify, and distribute this file freely
//  for both personal and commercial projects, provided that this notice
//  remains intact.
// ------------------------------------------------------------------------------

using UnityEngine;

namespace ran.utilities
{
    public abstract class PersistentSingleton<T> : Singleton<T> where T : MonoBehaviour
    {
        protected override void Awake()
        {
            base.Awake();

            if (Instance == this) DontDestroyOnLoad(gameObject);
        }
    }
}
