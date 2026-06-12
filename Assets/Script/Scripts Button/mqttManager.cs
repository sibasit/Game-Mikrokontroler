using System.Collections.Generic;
using UnityEngine;
using M2MqttUnity;
using uPLibrary.Networking.M2Mqtt.Messages;

public class mqttObj
{
    private string m_msg;
    public string msg { get { return m_msg; } set { if (m_msg == value) return; m_msg = value; } }
    private string m_topic;
    public string topic { get { return m_topic; } set { if (m_topic == value) return; m_topic = value; } }
}

public class mqttManager : M2MqttUnityClient
{
    [Header("MQTT topics")]
    public List<string> topicSubscribe = new List<string> {
        "escape/puzzle1/sequence",
        "escape/puzzle1/result",
        "escape/puzzle2/state",
        "escape/puzzle3/show"
    };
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
        set { if (m_isConnected == value) return; m_isConnected = value; if (OnConnectionSucceeded != null) { OnConnectionSucceeded(isConnected); } }
    }
    public event OnConnectionSucceededDelegate OnConnectionSucceeded;
    public delegate void OnConnectionSucceededDelegate(bool isConnected);

    public event System.Action<string[]> OnPuzzle1SequenceReceived;
    public event System.Action<bool, string> OnPuzzle1ResultReceived;
    public event System.Action<string> OnPuzzle2StateReceived;
    public event System.Action<int> OnPuzzle3ShowReceived;

    private List<mqttObj> eventMessages = new List<mqttObj>();

    public void Publish()
    {
        client.Publish(topicPublish, System.Text.Encoding.UTF8.GetBytes(messagePublish), MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE, false);
    }

    public void SetEncrypted(bool isEncrypted) { this.isEncrypted = isEncrypted; }
    protected override void OnConnecting() { base.OnConnecting(); }
    protected override void OnConnected() { base.OnConnected(); isConnected = true; if (autoTest) { Publish(); } }
    protected override void OnConnectionFailed(string errorMessage) { Debug.Log("[MQTT] GAGAL! " + errorMessage); }
    protected override void OnDisconnected() { isConnected = false; }
    protected override void OnConnectionLost() { }

    protected override void SubscribeTopics() { foreach (string item in topicSubscribe) client.Subscribe(new string[] { item }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE }); }
    protected override void UnsubscribeTopics() { foreach (string item in topicSubscribe) client.Unsubscribe(new string[] { item }); }

    protected override void Start() { base.Start(); }

    protected override void DecodeMessage(string topicReceived, byte[] message)
    {
        mqttObj incomingMsg = new mqttObj();
        incomingMsg.msg = System.Text.Encoding.UTF8.GetString(message);
        incomingMsg.topic = topicReceived;
        StoreMessage(incomingMsg);
        if (OnMessageArrived != null) { OnMessageArrived(incomingMsg); }

        if (topicReceived == "escape/puzzle1/sequence")
        {
            SequenceData data = JsonUtility.FromJson<SequenceData>(incomingMsg.msg);
            if (data != null && data.sequence != null) OnPuzzle1SequenceReceived?.Invoke(data.sequence);
        }
        else if (topicReceived == "escape/puzzle1/result")
        {
            ResultData data = JsonUtility.FromJson<ResultData>(incomingMsg.msg);
            if (data != null) OnPuzzle1ResultReceived?.Invoke(data.success, data.message);
        }
        else if (topicReceived == "escape/puzzle2/state")
        {
            OnPuzzle2StateReceived?.Invoke(incomingMsg.msg);
        }
        else if (topicReceived == "escape/puzzle3/show")
        {
            Puzzle3Data data = JsonUtility.FromJson<Puzzle3Data>(incomingMsg.msg);
            if (data != null) OnPuzzle3ShowReceived?.Invoke(data.digit);
        }
    }

    private void StoreMessage(mqttObj eventMsg) { if (eventMessages.Count > 50) eventMessages.Clear(); eventMessages.Add(eventMsg); }

    // PUBLISH METHODS
    public void PublishPuzzle1Start(int length) { PublishMessage("escape/puzzle1/start", $"{{\"length\":{length}}}"); }
    public void PublishPuzzle1Input(string color) { PublishMessage("escape/puzzle1/input", $"{{\"color\":\"{color}\"}}"); }

    public void PublishPuzzle2Start() { PublishMessage("escape/puzzle2/start", "start"); }
    public void PublishPuzzle2Stop() { PublishMessage("escape/puzzle2/stop", "stop"); }

    public void PublishPuzzle3Start(string secretCode) { PublishMessage("escape/puzzle3/start", $"{{\"code\":\"{secretCode}\"}}"); }
    public void PublishPuzzle3Show(int digit) { PublishMessage("escape/puzzle3/show", $"{{\"digit\":{digit}}}"); }
    public void PublishPuzzle3Stop() { PublishMessage("escape/puzzle3/stop", "stop"); }

    // ==========================================
    // PUBLISH METHODS LEVEL 4 (KOMPAS RADAR)
    // ==========================================
    public void PublishPuzzle4Start()
    {
        PublishMessage("escape/puzzle4/start", "start");
    }

    public void PublishPuzzle4Update(string colorDist, int servoAngle)
    {
        string payload = $"{{\"color\":\"{colorDist}\", \"angle\":{servoAngle}}}";
        PublishMessage("escape/puzzle4/update", payload);
    }

    public void PublishPuzzle4Stop()
    {
        PublishMessage("escape/puzzle4/stop", "stop");
    }

    public void PublishMessage(string topic, string message)
    {
        if (client != null && isConnected) client.Publish(topic, System.Text.Encoding.UTF8.GetBytes(message), MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE, false);
    }
    public void PublishPuzzle4Success(string color)
    {
        // Mengirim JSON: {"status":"success", "color":"red"}
        string payload = "{\"status\":\"success\", \"color\":\"" + color + "\"}";
        PublishMessage("escape/puzzle4/update", payload);
    }

    public void PublishPuzzle4Win()
    {
        PublishMessage("escape/puzzle4/update", "{\"status\":\"win\"}");
    }

    private void OnDestroy() { if (client != null && client.IsConnected) client.Disconnect(); }
    private void OnValidate() { if (autoTest) autoConnect = true; }
}

[System.Serializable]
public class SequenceData { public int length; public string[] sequence; }
[System.Serializable]
public class ResultData { public bool success; public string message; }
[System.Serializable]
public class Puzzle3Data { public int digit; }