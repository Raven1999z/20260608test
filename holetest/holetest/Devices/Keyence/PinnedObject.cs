using System;
using System.Runtime.InteropServices;

namespace holetest.Devices.Keyence
{
    /// <summary>固定托管缓冲区供 native API 写入，GetMeasurementData 等读数接口必须使用。</summary>
    public sealed class PinnedObject : IDisposable
    {
        private GCHandle _Handle;

        public IntPtr Pointer
        {
            get { return _Handle.AddrOfPinnedObject(); }
        }

        public PinnedObject(object target)
        {
            _Handle = GCHandle.Alloc(target, GCHandleType.Pinned);
        }

        public void Dispose()
        {
            _Handle.Free();
            _Handle = new GCHandle();
        }
    }
}
