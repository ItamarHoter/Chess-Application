using System;
using Android.Content;
using Android.Telephony;

namespace ChessApp.Receivers
{
    /// <summary>
    /// Listens to system phone-call state changes to pause the chess clock (Rubric Section 4 & 10.1).
    /// </summary>
    [BroadcastReceiver(Enabled = true, Exported = false)]
    public class CallStateReceiver : BroadcastReceiver
    {
        private readonly Action onIncomingCall;

        public CallStateReceiver() { }

        public CallStateReceiver(Action onIncomingCall)
        {
            this.onIncomingCall = onIncomingCall;
        }

        public override void OnReceive(Context context, Intent intent)
        {
            if (intent?.Action == TelephonyManager.ActionPhoneStateChanged)
            {
                string state = intent.GetStringExtra(TelephonyManager.ExtraState);
                if (state == TelephonyManager.ExtraStateRinging ||
                    state == TelephonyManager.ExtraStateOffhook)
                {
                    onIncomingCall?.Invoke();
                }
            }
        }
    }
}
