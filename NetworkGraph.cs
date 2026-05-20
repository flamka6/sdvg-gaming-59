// DecompilerFi decompiler from Assembly-CSharp.dll class: NetworkGraph
using Facepunch;
using Network;

public class NetworkGraph : SingletonComponent<NetworkGraph>
{
	public string bytesRcv
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesReceived));
		}
	}

	public string bytesRcvSecond
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesReceived_LastSecond));
		}
	}

	public string bytesSnd
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesSent));
		}
	}

	public string bytesSndSecond
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesSent_LastSecond));
		}
	}

	public ulong messagesInSendBuffer
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return 0uL;
			}
			return Net.cl.GetStat(null, NetworkPeer.StatTypeLong.MessagesInSendBuffer);
		}
	}

	public string BytesInSendBuffer
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesInSendBuffer));
		}
	}

	public ulong messagesInReSendBuffer
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return 0uL;
			}
			return Net.cl.GetStat(null, NetworkPeer.StatTypeLong.MessagesInResendBuffer);
		}
	}

	public string BytesInReSendBuffer
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.BytesInResendBuffer));
		}
	}

	public float packetLossAverage
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return 0f;
			}
			return (float)(double)Net.cl.GetStat(null, NetworkPeer.StatTypeLong.MessagesInResendBuffer) / 10000f;
		}
	}

	public float packetLossLastSecond
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return 0f;
			}
			return (float)(double)Net.cl.GetStat(null, NetworkPeer.StatTypeLong.MessagesInResendBuffer) / 10000f;
		}
	}

	public string throttledBytes
	{
		get
		{
			if (Net.cl == null || !Net.cl.IsConnected())
			{
				return string.Empty;
			}
			return Number.FormatMemory(Net.cl.GetStat(null, NetworkPeer.StatTypeLong.ThrottleBytes));
		}
	}
}
