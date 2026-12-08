using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class ClockHand : MonoBehaviour
{
    private int timeFullTurn;
    public float goBackStart;
    public int totalRotation;
    private Image hand;
    private GameObject start_Panel;
    void Awake()
    {
        timeFullTurn = BoucleGameplay.totalDayTime;
        hand = GetComponent<Image>();
    }

    public IEnumerator Rotate()
    {
        float elapsed = 0f;
        while (elapsed < BoucleGameplay.totalDayTime)
        {
            if (!BoucleGameplay.isPaused)
            {
                float rotation = math.lerp(0f, -totalRotation, elapsed / BoucleGameplay.totalDayTime);
                hand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rotation);
                elapsed += Time.deltaTime * BoucleGameplay.speedMult;
            }
            yield return null;
        }
    }

    public IEnumerator BasePos()
    {
        float elapsed = 0f;
        float oldRotation = hand.rectTransform.localEulerAngles.z;
        while (elapsed < goBackStart)
        {
            if (!BoucleGameplay.isPaused)
            {
                float rotation = math.lerp(oldRotation, 0f, elapsed / goBackStart);
                hand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rotation);
                elapsed += Time.deltaTime * BoucleGameplay.speedMult;
            }
            yield return null;
        }
    }
}
