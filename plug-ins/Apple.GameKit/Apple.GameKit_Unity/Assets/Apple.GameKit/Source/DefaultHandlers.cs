#if UNITY_IOS
using System;
using System.Runtime.InteropServices;
using AOT;
using Apple.Core.Runtime;
using UnityEngine;

namespace Apple.GameKit
{
    public static class DefaultNSExceptionHandler
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Init()
        {
            try
            {
                Interop.DefaultNSExceptionHandler_Set(ThrowNSException);
            }
            catch (DllNotFoundException)
            {
                Debug.Log("[Apple.GameKit] Native GameKit wrapper not available on this platform. Skipping NSException handler registration.");
            }
        }

        [MonoPInvokeCallback(typeof(NSExceptionCallback))]
        private static void ThrowNSException(IntPtr nsExceptionPtr)
        {
            InteropReference.PointerCast<NSException>(nsExceptionPtr).Throw();
        }

        private static class Interop
        {
            [DllImport(InteropUtility.DLLName)]
            public static extern void DefaultNSExceptionHandler_Set(NSExceptionCallback callback);
        }
    }

    public static class DefaultNSErrorHandler
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Init()
        {
            try
            {
                Interop.DefaultNSErrorHandler_Set(ThrowNSError);
            }
            catch (DllNotFoundException)
            {
                Debug.Log("[Apple.GameKit] Native GameKit wrapper not available on this platform. Skipping NSError handler registration.");
            }
        }

        [MonoPInvokeCallback(typeof(NSErrorCallback))]
        private static void ThrowNSError(IntPtr nsErrorPtr)
        {
            throw new GameKitException(nsErrorPtr);
        }

        private static class Interop
        {
            [DllImport(InteropUtility.DLLName)]
            public static extern void DefaultNSErrorHandler_Set(NSErrorCallback callback);
        }
    }
}
#endif
