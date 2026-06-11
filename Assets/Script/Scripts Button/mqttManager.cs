using System.Collections.Generic;
using UnityEngine;
using M2MqttUnity;
using uPLibrary.Networking.M2Mqtt.Messages;

public class mqttObj
{
    private string m_msg;
    public string msg
    {
        get { return m_msg; }
        set { if (m_msg == value) return; m_msg = value; }
    }
    private string m_topic;
    public string topic
    {
        get { return m_topic; }
        set { if (m_topic == value) return; m_topic = value; }
    }
}

public class mqttManager : M2MqttUnityClient
{
    [Header("MQTT topics")]
    public List<string> topicSubscribe = new List<string> { "escape/puzzle1/sequence", "escape/puzzle1/result" };
    public string topicPublish = "";
    public string messagePublish = "";
    public bool autoTest = false;

    mqttObj mqttObject = new mqttObj();

    public event OnMessageArrivedDelegate OnMessageArrived;
    public delegate void OnMessageArrivedDelegate(mqttObj mqttObject);

    private bool m_isConnected;
    public bool isConnected
    {
        get { return m_isConnected; }
        set
        {
            if (m_isConnected == value) return;
            m_isConnected = value;
            if (OnConnectionSucceeded != null) { OnConnectionSucceeded(isConnected); }
        }
    }
    public event OnConnectionSucceededDelegate OnConnectionSucceeded;
    public delegate void OnConnectionSucceededDelegate(bool isConnected);

    // Event Khusus Puzzle 1
    public event System.Action<string[]> OnPuzzle1SequenceReceived;
    public event System.Action<bool, string> OnPuzzle1ResultReceived;

    private List<mqttObj> eventMessages = new List<mqttObj>();

    public void Publish()
    {
        client.Publish(topicPublish, System.Text.Encoding.UTF8.GetBytes(messagePublish), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
        Debug.Log("Test message published");
    }
    public void SetEncrypted(bool isEncrypted) { this.isEncrypted = isEncrypted; }

    protected override void OnConnecting() { base.OnConnecting(); }

    protected override void OnConnected()
    {
        base.OnConnected();
        isConnected = true;

        // TAMBAHKAN BARIS INI:
        Debug.Log("[MQTT] BERHASIL TERHUBUNG KE BROKER!");

        if (autoTest) { Publish(); }
    }


    protected override void OnConnectionFailed(string errorMessage)
    {
        // TAMBAHKAN BARIS INI:
        Debug.Log("[MQTT] KONEKSI GAGAL! " + errorMessage);
    }
    protected override void OnDisconnected() { Debug.Log("Disconnected."); isConnected = false; }
    protected override void OnConnectionLost() { Debug.Log("CONNECTION LOST!"); }

    protected override void SubscribeTopics()
    {
        foreach (string item in topicSubscribe)
        {
            client.Subscribe(new string[] { item }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
        }
    }

    protected override void UnsubscribeTopics()
    {
        foreach (string item in topicSubscribe)
        {
            client.Unsubscribe(new string[] { item });
        }
    }

    protected override void Start() { base.Start(); }

    protected override void DecodeMessage(string topicReceived, byte[] message)
    {
        mqttObj incomingMsg = new mqttObj();
        incomingMsg.msg = System.Text.Encoding.UTF8.GetString(message);
        incomingMsg.topic = topicReceived;

        Debug.Log("Received: " + incomingMsg.msg + " from topic: " + incomingMsg.topic);

        StoreMessage(incomingMsg);

        if (OnMessageArrived != null) { OnMessageArrived(incomingMsg); }

        // ==========================================
        // PARSE JSON MENGGUNAKAN JsonUtility BAWAAN UNITY
        // ==========================================
        if (topicReceived == "escape/puzzle1/sequence")
        {
            SequenceData data = JsonUtility.FromJson<SequenceData>(incomingMsg.msg);
            if (data != null && data.sequence != null)
            {
                OnPuzzle1SequenceReceived?.Invoke(data.sequence);
            }
        }
        else if (topicReceived == "escape/puzzle1/result")
        {
            ResultData data = JsonUtility.FromJson<ResultData>(incomingMsg.msg);
            if (data != null)
            {
                OnPuzzle1ResultReceived?.Invoke(data.success, data.message);
            }
        }
    }

    private void StoreMessage(mqttObj eventMsg)
    {
        if (eventMessages.Count > 50) eventMessages.Clear();
        eventMessages.Add(eventMsg);
    }

    protected override void Update() { base.Update(); }

    // Fungsi Publish untuk Puzzle 1
    public void PublishPuzzle1Start(int length)
    {
        string payload = $"{{\"length\":{length}}}";
        PublishMessage("escape/puzzle1/start", payload);
    }

    public void PublishPuzzle1Input(string color)
    {
        string payload = $"{{\"color\":\"{color}\"}}";
        PublishMessage("escape/puzzle1/input", payload);
    }

    public void PublishMessage(string topic, string message)
    {
        if (client != null && isConnected)
        {
            client.Publish(topic, System.Text.Encoding.UTF8.GetBytes(message), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
        }
    }

    private void OnDestroy()
    {
        // Cek langsung ke client, bukan memanggil fungsi Disconnect() yang pakai Coroutine
        if (client != null && client.IsConnected)
        {
            client.Disconnect();
        }
    }
    private void OnValidate() { if (autoTest) autoConnect = true; }
}

// ==========================================
// CLASS PEMBANTU UNTUK JSON UTILITY (WAJIB DITARUH DI SINI)
// ==========================================
[System.Serializable]
public class SequenceData
{
    public int length;
    public string[] sequence;
}

[System.Serializable]
public class ResultData
{
    public bool success;
    public string message;
}