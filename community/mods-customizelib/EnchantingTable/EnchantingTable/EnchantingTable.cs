using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using Il2CppSystem;
using UnityEngine;

namespace EnchantingTable;

public class EnchantingTable : MonoBehaviour
{
	public static int PlantID = -2006;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	private void Awake()
	{
		Extensions.GetOrAddComponent<TravelMgr>((Component)(object)GameAPP.Instance);
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart)
		{
			InGameUI.Instance.MoneyBank.SetActive(true);
		}
	}

	public void OnMouseUpAsButton()
	{
		UseCard(Mouse.Instance);
	}

	public void UseCard(Mouse mouse)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e6: Invalid comparison between Unknown and I4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		//IL_23eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f2: Invalid comparison between Unknown and I4
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_1288: Invalid comparison between Unknown and I4
		//IL_23f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fe: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_2543: Unknown result type (might be due to invalid IL or missing references)
		//IL_2548: Unknown result type (might be due to invalid IL or missing references)
		//IL_254d: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2501: Unknown result type (might be due to invalid IL or missing references)
		//IL_2506: Unknown result type (might be due to invalid IL or missing references)
		//IL_2403: Unknown result type (might be due to invalid IL or missing references)
		//IL_240a: Invalid comparison between Unknown and I4
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_240f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2416: Invalid comparison between Unknown and I4
		//IL_12a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a9: Invalid comparison between Unknown and I4
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_241b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2422: Invalid comparison between Unknown and I4
		//IL_1495: Unknown result type (might be due to invalid IL or missing references)
		//IL_149c: Invalid comparison between Unknown and I4
		//IL_12ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b5: Invalid comparison between Unknown and I4
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Invalid comparison between Unknown and I4
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		//IL_2427: Unknown result type (might be due to invalid IL or missing references)
		//IL_242e: Invalid comparison between Unknown and I4
		//IL_14ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b1: Invalid comparison between Unknown and I4
		//IL_1426: Unknown result type (might be due to invalid IL or missing references)
		//IL_142b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c1: Invalid comparison between Unknown and I4
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		//IL_2433: Unknown result type (might be due to invalid IL or missing references)
		//IL_243a: Invalid comparison between Unknown and I4
		//IL_14b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Invalid comparison between Unknown and I4
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cd: Invalid comparison between Unknown and I4
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Invalid comparison between Unknown and I4
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Invalid comparison between Unknown and I4
		//IL_243f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2446: Invalid comparison between Unknown and I4
		//IL_16a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b0: Invalid comparison between Unknown and I4
		//IL_14c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c9: Invalid comparison between Unknown and I4
		//IL_12d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d9: Invalid comparison between Unknown and I4
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Invalid comparison between Unknown and I4
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_244b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2452: Invalid comparison between Unknown and I4
		//IL_16c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c5: Invalid comparison between Unknown and I4
		//IL_163a: Unknown result type (might be due to invalid IL or missing references)
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1644: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d5: Invalid comparison between Unknown and I4
		//IL_12de: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e5: Invalid comparison between Unknown and I4
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Invalid comparison between Unknown and I4
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Invalid comparison between Unknown and I4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Invalid comparison between Unknown and I4
		//IL_2457: Unknown result type (might be due to invalid IL or missing references)
		//IL_245e: Invalid comparison between Unknown and I4
		//IL_16ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d1: Invalid comparison between Unknown and I4
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e1: Invalid comparison between Unknown and I4
		//IL_12ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Invalid comparison between Unknown and I4
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Invalid comparison between Unknown and I4
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Invalid comparison between Unknown and I4
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Invalid comparison between Unknown and I4
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Invalid comparison between Unknown and I4
		//IL_2463: Unknown result type (might be due to invalid IL or missing references)
		//IL_246a: Invalid comparison between Unknown and I4
		//IL_18bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c4: Invalid comparison between Unknown and I4
		//IL_16d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Invalid comparison between Unknown and I4
		//IL_14e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ed: Invalid comparison between Unknown and I4
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fd: Invalid comparison between Unknown and I4
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Invalid comparison between Unknown and I4
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Invalid comparison between Unknown and I4
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Invalid comparison between Unknown and I4
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Invalid comparison between Unknown and I4
		//IL_246c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2473: Invalid comparison between Unknown and I4
		//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d9: Invalid comparison between Unknown and I4
		//IL_184e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1853: Unknown result type (might be due to invalid IL or missing references)
		//IL_1858: Unknown result type (might be due to invalid IL or missing references)
		//IL_17db: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Invalid comparison between Unknown and I4
		//IL_14f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Invalid comparison between Unknown and I4
		//IL_1302: Unknown result type (might be due to invalid IL or missing references)
		//IL_1309: Invalid comparison between Unknown and I4
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Invalid comparison between Unknown and I4
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Invalid comparison between Unknown and I4
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_2475: Unknown result type (might be due to invalid IL or missing references)
		//IL_247c: Invalid comparison between Unknown and I4
		//IL_18de: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e5: Invalid comparison between Unknown and I4
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f5: Invalid comparison between Unknown and I4
		//IL_14fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1505: Invalid comparison between Unknown and I4
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Invalid comparison between Unknown and I4
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Invalid comparison between Unknown and I4
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Invalid comparison between Unknown and I4
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Invalid comparison between Unknown and I4
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Invalid comparison between Unknown and I4
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_247e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2485: Invalid comparison between Unknown and I4
		//IL_1ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad8: Invalid comparison between Unknown and I4
		//IL_18ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f1: Invalid comparison between Unknown and I4
		//IL_16fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Invalid comparison between Unknown and I4
		//IL_150a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Invalid comparison between Unknown and I4
		//IL_131a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1321: Invalid comparison between Unknown and I4
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Invalid comparison between Unknown and I4
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Invalid comparison between Unknown and I4
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Invalid comparison between Unknown and I4
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Invalid comparison between Unknown and I4
		//IL_2487: Unknown result type (might be due to invalid IL or missing references)
		//IL_248e: Invalid comparison between Unknown and I4
		//IL_1aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aed: Invalid comparison between Unknown and I4
		//IL_1a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fd: Invalid comparison between Unknown and I4
		//IL_1706: Unknown result type (might be due to invalid IL or missing references)
		//IL_170d: Invalid comparison between Unknown and I4
		//IL_1516: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Invalid comparison between Unknown and I4
		//IL_1323: Unknown result type (might be due to invalid IL or missing references)
		//IL_132a: Invalid comparison between Unknown and I4
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Invalid comparison between Unknown and I4
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Invalid comparison between Unknown and I4
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Invalid comparison between Unknown and I4
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Invalid comparison between Unknown and I4
		//IL_2490: Unknown result type (might be due to invalid IL or missing references)
		//IL_2497: Invalid comparison between Unknown and I4
		//IL_1af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af9: Invalid comparison between Unknown and I4
		//IL_1902: Unknown result type (might be due to invalid IL or missing references)
		//IL_1909: Invalid comparison between Unknown and I4
		//IL_1712: Unknown result type (might be due to invalid IL or missing references)
		//IL_1719: Invalid comparison between Unknown and I4
		//IL_1522: Unknown result type (might be due to invalid IL or missing references)
		//IL_1529: Invalid comparison between Unknown and I4
		//IL_132c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1333: Invalid comparison between Unknown and I4
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3b: Invalid comparison between Unknown and I4
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Invalid comparison between Unknown and I4
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Invalid comparison between Unknown and I4
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Invalid comparison between Unknown and I4
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Invalid comparison between Unknown and I4
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_2499: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a0: Invalid comparison between Unknown and I4
		//IL_1ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cec: Invalid comparison between Unknown and I4
		//IL_1afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b05: Invalid comparison between Unknown and I4
		//IL_190e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1915: Invalid comparison between Unknown and I4
		//IL_171e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1725: Invalid comparison between Unknown and I4
		//IL_152e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1535: Invalid comparison between Unknown and I4
		//IL_1335: Unknown result type (might be due to invalid IL or missing references)
		//IL_133c: Invalid comparison between Unknown and I4
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Invalid comparison between Unknown and I4
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Invalid comparison between Unknown and I4
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Invalid comparison between Unknown and I4
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Invalid comparison between Unknown and I4
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Invalid comparison between Unknown and I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_24a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a9: Invalid comparison between Unknown and I4
		//IL_1cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d01: Invalid comparison between Unknown and I4
		//IL_1c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b11: Invalid comparison between Unknown and I4
		//IL_191a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1921: Invalid comparison between Unknown and I4
		//IL_172a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1731: Invalid comparison between Unknown and I4
		//IL_1537: Unknown result type (might be due to invalid IL or missing references)
		//IL_153e: Invalid comparison between Unknown and I4
		//IL_133e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1345: Invalid comparison between Unknown and I4
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Invalid comparison between Unknown and I4
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Invalid comparison between Unknown and I4
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Invalid comparison between Unknown and I4
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Invalid comparison between Unknown and I4
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Invalid comparison between Unknown and I4
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Invalid comparison between Unknown and I4
		//IL_24ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b2: Invalid comparison between Unknown and I4
		//IL_1d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0d: Invalid comparison between Unknown and I4
		//IL_1b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1d: Invalid comparison between Unknown and I4
		//IL_1926: Unknown result type (might be due to invalid IL or missing references)
		//IL_192d: Invalid comparison between Unknown and I4
		//IL_1736: Unknown result type (might be due to invalid IL or missing references)
		//IL_173d: Invalid comparison between Unknown and I4
		//IL_1540: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Invalid comparison between Unknown and I4
		//IL_1347: Unknown result type (might be due to invalid IL or missing references)
		//IL_134e: Invalid comparison between Unknown and I4
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Invalid comparison between Unknown and I4
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Invalid comparison between Unknown and I4
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Invalid comparison between Unknown and I4
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Invalid comparison between Unknown and I4
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Invalid comparison between Unknown and I4
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Invalid comparison between Unknown and I4
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Invalid comparison between Unknown and I4
		//IL_24b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bb: Invalid comparison between Unknown and I4
		//IL_1ef9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f00: Invalid comparison between Unknown and I4
		//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d19: Invalid comparison between Unknown and I4
		//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b29: Invalid comparison between Unknown and I4
		//IL_1932: Unknown result type (might be due to invalid IL or missing references)
		//IL_1939: Invalid comparison between Unknown and I4
		//IL_1742: Unknown result type (might be due to invalid IL or missing references)
		//IL_1749: Invalid comparison between Unknown and I4
		//IL_1549: Unknown result type (might be due to invalid IL or missing references)
		//IL_1550: Invalid comparison between Unknown and I4
		//IL_1350: Unknown result type (might be due to invalid IL or missing references)
		//IL_1357: Invalid comparison between Unknown and I4
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Invalid comparison between Unknown and I4
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Invalid comparison between Unknown and I4
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Invalid comparison between Unknown and I4
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Invalid comparison between Unknown and I4
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Invalid comparison between Unknown and I4
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Invalid comparison between Unknown and I4
		//IL_24bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Invalid comparison between Unknown and I4
		//IL_1f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f15: Invalid comparison between Unknown and I4
		//IL_1e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d25: Invalid comparison between Unknown and I4
		//IL_1b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b35: Invalid comparison between Unknown and I4
		//IL_193e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1945: Invalid comparison between Unknown and I4
		//IL_174b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1752: Invalid comparison between Unknown and I4
		//IL_1552: Unknown result type (might be due to invalid IL or missing references)
		//IL_1559: Invalid comparison between Unknown and I4
		//IL_1359: Unknown result type (might be due to invalid IL or missing references)
		//IL_1360: Invalid comparison between Unknown and I4
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d70: Invalid comparison between Unknown and I4
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Invalid comparison between Unknown and I4
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Invalid comparison between Unknown and I4
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Invalid comparison between Unknown and I4
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Invalid comparison between Unknown and I4
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Invalid comparison between Unknown and I4
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Invalid comparison between Unknown and I4
		//IL_24c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ca: Invalid comparison between Unknown and I4
		//IL_1f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f21: Invalid comparison between Unknown and I4
		//IL_1d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d31: Invalid comparison between Unknown and I4
		//IL_1b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b41: Invalid comparison between Unknown and I4
		//IL_194a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1951: Invalid comparison between Unknown and I4
		//IL_1754: Unknown result type (might be due to invalid IL or missing references)
		//IL_175b: Invalid comparison between Unknown and I4
		//IL_155b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1562: Invalid comparison between Unknown and I4
		//IL_1362: Unknown result type (might be due to invalid IL or missing references)
		//IL_1369: Invalid comparison between Unknown and I4
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f63: Invalid comparison between Unknown and I4
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Invalid comparison between Unknown and I4
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Invalid comparison between Unknown and I4
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Invalid comparison between Unknown and I4
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Invalid comparison between Unknown and I4
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Invalid comparison between Unknown and I4
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Invalid comparison between Unknown and I4
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Invalid comparison between Unknown and I4
		//IL_24cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d3: Invalid comparison between Unknown and I4
		//IL_210d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2114: Invalid comparison between Unknown and I4
		//IL_1f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2d: Invalid comparison between Unknown and I4
		//IL_1d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3d: Invalid comparison between Unknown and I4
		//IL_1b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4d: Invalid comparison between Unknown and I4
		//IL_1956: Unknown result type (might be due to invalid IL or missing references)
		//IL_195d: Invalid comparison between Unknown and I4
		//IL_175d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1764: Invalid comparison between Unknown and I4
		//IL_1564: Unknown result type (might be due to invalid IL or missing references)
		//IL_156b: Invalid comparison between Unknown and I4
		//IL_136b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Invalid comparison between Unknown and I4
		//IL_115e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1165: Invalid comparison between Unknown and I4
		//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Invalid comparison between Unknown and I4
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Invalid comparison between Unknown and I4
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Invalid comparison between Unknown and I4
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Invalid comparison between Unknown and I4
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Invalid comparison between Unknown and I4
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Invalid comparison between Unknown and I4
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Invalid comparison between Unknown and I4
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Invalid comparison between Unknown and I4
		//IL_24d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24dc: Invalid comparison between Unknown and I4
		//IL_230f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2316: Invalid comparison between Unknown and I4
		//IL_2126: Unknown result type (might be due to invalid IL or missing references)
		//IL_2129: Invalid comparison between Unknown and I4
		//IL_209e: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_202b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2030: Unknown result type (might be due to invalid IL or missing references)
		//IL_2035: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f39: Invalid comparison between Unknown and I4
		//IL_1d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d49: Invalid comparison between Unknown and I4
		//IL_1b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b59: Invalid comparison between Unknown and I4
		//IL_195f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1966: Invalid comparison between Unknown and I4
		//IL_1766: Unknown result type (might be due to invalid IL or missing references)
		//IL_176d: Invalid comparison between Unknown and I4
		//IL_156d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1574: Invalid comparison between Unknown and I4
		//IL_1374: Unknown result type (might be due to invalid IL or missing references)
		//IL_137b: Invalid comparison between Unknown and I4
		//IL_0f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Invalid comparison between Unknown and I4
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Invalid comparison between Unknown and I4
		//IL_0b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Invalid comparison between Unknown and I4
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Invalid comparison between Unknown and I4
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Invalid comparison between Unknown and I4
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Invalid comparison between Unknown and I4
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Invalid comparison between Unknown and I4
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Invalid comparison between Unknown and I4
		//IL_24de: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e5: Invalid comparison between Unknown and I4
		//IL_212e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2135: Invalid comparison between Unknown and I4
		//IL_1f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f45: Invalid comparison between Unknown and I4
		//IL_1d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d55: Invalid comparison between Unknown and I4
		//IL_1b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b65: Invalid comparison between Unknown and I4
		//IL_1968: Unknown result type (might be due to invalid IL or missing references)
		//IL_196f: Invalid comparison between Unknown and I4
		//IL_176f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1776: Invalid comparison between Unknown and I4
		//IL_1576: Unknown result type (might be due to invalid IL or missing references)
		//IL_157d: Invalid comparison between Unknown and I4
		//IL_137d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1381: Invalid comparison between Unknown and I4
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1197: Unknown result type (might be due to invalid IL or missing references)
		//IL_119c: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Invalid comparison between Unknown and I4
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da0: Invalid comparison between Unknown and I4
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Invalid comparison between Unknown and I4
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Invalid comparison between Unknown and I4
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Invalid comparison between Unknown and I4
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Invalid comparison between Unknown and I4
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Invalid comparison between Unknown and I4
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Invalid comparison between Unknown and I4
		//IL_23a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2348: Unknown result type (might be due to invalid IL or missing references)
		//IL_234d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2352: Unknown result type (might be due to invalid IL or missing references)
		//IL_213a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2141: Invalid comparison between Unknown and I4
		//IL_1f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f51: Invalid comparison between Unknown and I4
		//IL_1d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d61: Invalid comparison between Unknown and I4
		//IL_1b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b71: Invalid comparison between Unknown and I4
		//IL_1971: Unknown result type (might be due to invalid IL or missing references)
		//IL_1978: Invalid comparison between Unknown and I4
		//IL_1778: Unknown result type (might be due to invalid IL or missing references)
		//IL_177f: Invalid comparison between Unknown and I4
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1586: Invalid comparison between Unknown and I4
		//IL_1383: Unknown result type (might be due to invalid IL or missing references)
		//IL_138a: Invalid comparison between Unknown and I4
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1093: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9c: Invalid comparison between Unknown and I4
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Invalid comparison between Unknown and I4
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Invalid comparison between Unknown and I4
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Invalid comparison between Unknown and I4
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Invalid comparison between Unknown and I4
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Invalid comparison between Unknown and I4
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Invalid comparison between Unknown and I4
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Invalid comparison between Unknown and I4
		//IL_22b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_223f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2244: Unknown result type (might be due to invalid IL or missing references)
		//IL_2249: Unknown result type (might be due to invalid IL or missing references)
		//IL_2146: Unknown result type (might be due to invalid IL or missing references)
		//IL_214d: Invalid comparison between Unknown and I4
		//IL_1f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5d: Invalid comparison between Unknown and I4
		//IL_1d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6d: Invalid comparison between Unknown and I4
		//IL_1b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7a: Invalid comparison between Unknown and I4
		//IL_197a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1981: Invalid comparison between Unknown and I4
		//IL_1781: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Invalid comparison between Unknown and I4
		//IL_1588: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Invalid comparison between Unknown and I4
		//IL_138c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1393: Invalid comparison between Unknown and I4
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa8: Invalid comparison between Unknown and I4
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db8: Invalid comparison between Unknown and I4
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Invalid comparison between Unknown and I4
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Invalid comparison between Unknown and I4
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Invalid comparison between Unknown and I4
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Invalid comparison between Unknown and I4
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Invalid comparison between Unknown and I4
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Invalid comparison between Unknown and I4
		//IL_2152: Unknown result type (might be due to invalid IL or missing references)
		//IL_2159: Invalid comparison between Unknown and I4
		//IL_1f62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f69: Invalid comparison between Unknown and I4
		//IL_1d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d79: Invalid comparison between Unknown and I4
		//IL_1b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b83: Invalid comparison between Unknown and I4
		//IL_1983: Unknown result type (might be due to invalid IL or missing references)
		//IL_198a: Invalid comparison between Unknown and I4
		//IL_178a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1791: Invalid comparison between Unknown and I4
		//IL_1591: Unknown result type (might be due to invalid IL or missing references)
		//IL_1595: Invalid comparison between Unknown and I4
		//IL_1395: Unknown result type (might be due to invalid IL or missing references)
		//IL_139c: Invalid comparison between Unknown and I4
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Invalid comparison between Unknown and I4
		//IL_0dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Invalid comparison between Unknown and I4
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Invalid comparison between Unknown and I4
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Invalid comparison between Unknown and I4
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Invalid comparison between Unknown and I4
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Invalid comparison between Unknown and I4
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Invalid comparison between Unknown and I4
		//IL_215e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2165: Invalid comparison between Unknown and I4
		//IL_1f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f75: Invalid comparison between Unknown and I4
		//IL_1d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d85: Invalid comparison between Unknown and I4
		//IL_1b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8c: Invalid comparison between Unknown and I4
		//IL_198c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1993: Invalid comparison between Unknown and I4
		//IL_1793: Unknown result type (might be due to invalid IL or missing references)
		//IL_179a: Invalid comparison between Unknown and I4
		//IL_1597: Unknown result type (might be due to invalid IL or missing references)
		//IL_159e: Invalid comparison between Unknown and I4
		//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Invalid comparison between Unknown and I4
		//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Invalid comparison between Unknown and I4
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdd: Invalid comparison between Unknown and I4
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Invalid comparison between Unknown and I4
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Invalid comparison between Unknown and I4
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Invalid comparison between Unknown and I4
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Invalid comparison between Unknown and I4
		//IL_216a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2171: Invalid comparison between Unknown and I4
		//IL_1f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f81: Invalid comparison between Unknown and I4
		//IL_1d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8e: Invalid comparison between Unknown and I4
		//IL_1b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b95: Invalid comparison between Unknown and I4
		//IL_1995: Unknown result type (might be due to invalid IL or missing references)
		//IL_199c: Invalid comparison between Unknown and I4
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a3: Invalid comparison between Unknown and I4
		//IL_15a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a7: Invalid comparison between Unknown and I4
		//IL_0fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Invalid comparison between Unknown and I4
		//IL_0dd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Invalid comparison between Unknown and I4
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Invalid comparison between Unknown and I4
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Invalid comparison between Unknown and I4
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Invalid comparison between Unknown and I4
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Invalid comparison between Unknown and I4
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Invalid comparison between Unknown and I4
		//IL_2176: Unknown result type (might be due to invalid IL or missing references)
		//IL_217d: Invalid comparison between Unknown and I4
		//IL_1f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8d: Invalid comparison between Unknown and I4
		//IL_1d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d97: Invalid comparison between Unknown and I4
		//IL_1b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9e: Invalid comparison between Unknown and I4
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a5: Invalid comparison between Unknown and I4
		//IL_17a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a9: Invalid comparison between Unknown and I4
		//IL_15a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b0: Invalid comparison between Unknown and I4
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Invalid comparison between Unknown and I4
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Invalid comparison between Unknown and I4
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Invalid comparison between Unknown and I4
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Invalid comparison between Unknown and I4
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Invalid comparison between Unknown and I4
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Invalid comparison between Unknown and I4
		//IL_2182: Unknown result type (might be due to invalid IL or missing references)
		//IL_2189: Invalid comparison between Unknown and I4
		//IL_1f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f99: Invalid comparison between Unknown and I4
		//IL_1d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da0: Invalid comparison between Unknown and I4
		//IL_1ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba7: Invalid comparison between Unknown and I4
		//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ae: Invalid comparison between Unknown and I4
		//IL_17ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b2: Invalid comparison between Unknown and I4
		//IL_0fdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Invalid comparison between Unknown and I4
		//IL_0dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df1: Invalid comparison between Unknown and I4
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Invalid comparison between Unknown and I4
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Invalid comparison between Unknown and I4
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Invalid comparison between Unknown and I4
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Invalid comparison between Unknown and I4
		//IL_218e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2195: Invalid comparison between Unknown and I4
		//IL_1f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa2: Invalid comparison between Unknown and I4
		//IL_1da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da9: Invalid comparison between Unknown and I4
		//IL_1ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb0: Invalid comparison between Unknown and I4
		//IL_19b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b7: Invalid comparison between Unknown and I4
		//IL_17b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bb: Invalid comparison between Unknown and I4
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Invalid comparison between Unknown and I4
		//IL_0df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Invalid comparison between Unknown and I4
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Invalid comparison between Unknown and I4
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a08: Invalid comparison between Unknown and I4
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Invalid comparison between Unknown and I4
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Invalid comparison between Unknown and I4
		//IL_219a: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a1: Invalid comparison between Unknown and I4
		//IL_1fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fab: Invalid comparison between Unknown and I4
		//IL_1dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db2: Invalid comparison between Unknown and I4
		//IL_1bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Invalid comparison between Unknown and I4
		//IL_19b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bd: Invalid comparison between Unknown and I4
		//IL_17bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c4: Invalid comparison between Unknown and I4
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffc: Invalid comparison between Unknown and I4
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e03: Invalid comparison between Unknown and I4
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Invalid comparison between Unknown and I4
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a11: Invalid comparison between Unknown and I4
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Invalid comparison between Unknown and I4
		//IL_21a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Invalid comparison between Unknown and I4
		//IL_1fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb4: Invalid comparison between Unknown and I4
		//IL_1db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbb: Invalid comparison between Unknown and I4
		//IL_1bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc2: Invalid comparison between Unknown and I4
		//IL_19bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c6: Invalid comparison between Unknown and I4
		//IL_0ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1005: Invalid comparison between Unknown and I4
		//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Invalid comparison between Unknown and I4
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Invalid comparison between Unknown and I4
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Invalid comparison between Unknown and I4
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Invalid comparison between Unknown and I4
		//IL_21af: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b6: Invalid comparison between Unknown and I4
		//IL_1fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbd: Invalid comparison between Unknown and I4
		//IL_1dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc4: Invalid comparison between Unknown and I4
		//IL_1bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bcb: Invalid comparison between Unknown and I4
		//IL_19c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cf: Invalid comparison between Unknown and I4
		//IL_1007: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Invalid comparison between Unknown and I4
		//IL_0e0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e15: Invalid comparison between Unknown and I4
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Invalid comparison between Unknown and I4
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Invalid comparison between Unknown and I4
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Invalid comparison between Unknown and I4
		//IL_21b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bf: Invalid comparison between Unknown and I4
		//IL_1fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc6: Invalid comparison between Unknown and I4
		//IL_1dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcd: Invalid comparison between Unknown and I4
		//IL_1bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd1: Invalid comparison between Unknown and I4
		//IL_19d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d8: Invalid comparison between Unknown and I4
		//IL_1010: Unknown result type (might be due to invalid IL or missing references)
		//IL_1017: Invalid comparison between Unknown and I4
		//IL_0e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Invalid comparison between Unknown and I4
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Invalid comparison between Unknown and I4
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Invalid comparison between Unknown and I4
		//IL_21c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c8: Invalid comparison between Unknown and I4
		//IL_1fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fcf: Invalid comparison between Unknown and I4
		//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd6: Invalid comparison between Unknown and I4
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bda: Invalid comparison between Unknown and I4
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Invalid comparison between Unknown and I4
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Invalid comparison between Unknown and I4
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Invalid comparison between Unknown and I4
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Invalid comparison between Unknown and I4
		//IL_21ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d1: Invalid comparison between Unknown and I4
		//IL_1fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd8: Invalid comparison between Unknown and I4
		//IL_1dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ddf: Invalid comparison between Unknown and I4
		//IL_1bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be3: Invalid comparison between Unknown and I4
		//IL_1022: Unknown result type (might be due to invalid IL or missing references)
		//IL_1029: Invalid comparison between Unknown and I4
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Invalid comparison between Unknown and I4
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Invalid comparison between Unknown and I4
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Invalid comparison between Unknown and I4
		//IL_21d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21da: Invalid comparison between Unknown and I4
		//IL_1fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe1: Invalid comparison between Unknown and I4
		//IL_1de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de5: Invalid comparison between Unknown and I4
		//IL_1be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bec: Invalid comparison between Unknown and I4
		//IL_102b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1032: Invalid comparison between Unknown and I4
		//IL_0e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Invalid comparison between Unknown and I4
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Invalid comparison between Unknown and I4
		//IL_21dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_21e3: Invalid comparison between Unknown and I4
		//IL_1fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fea: Invalid comparison between Unknown and I4
		//IL_1de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dee: Invalid comparison between Unknown and I4
		//IL_1034: Unknown result type (might be due to invalid IL or missing references)
		//IL_103b: Invalid comparison between Unknown and I4
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e42: Invalid comparison between Unknown and I4
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c46: Invalid comparison between Unknown and I4
		//IL_21e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ec: Invalid comparison between Unknown and I4
		//IL_1fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff3: Invalid comparison between Unknown and I4
		//IL_1df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df7: Invalid comparison between Unknown and I4
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1044: Invalid comparison between Unknown and I4
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Invalid comparison between Unknown and I4
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4f: Invalid comparison between Unknown and I4
		//IL_21ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f5: Invalid comparison between Unknown and I4
		//IL_1ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff9: Invalid comparison between Unknown and I4
		//IL_1df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e00: Invalid comparison between Unknown and I4
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_104d: Invalid comparison between Unknown and I4
		//IL_0e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e51: Invalid comparison between Unknown and I4
		//IL_21f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Invalid comparison between Unknown and I4
		//IL_1ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2002: Invalid comparison between Unknown and I4
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1056: Invalid comparison between Unknown and I4
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Invalid comparison between Unknown and I4
		//IL_2200: Unknown result type (might be due to invalid IL or missing references)
		//IL_2207: Invalid comparison between Unknown and I4
		//IL_2004: Unknown result type (might be due to invalid IL or missing references)
		//IL_200b: Invalid comparison between Unknown and I4
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_105c: Invalid comparison between Unknown and I4
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Invalid comparison between Unknown and I4
		//IL_2209: Unknown result type (might be due to invalid IL or missing references)
		//IL_220d: Invalid comparison between Unknown and I4
		//IL_200d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2014: Invalid comparison between Unknown and I4
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Invalid comparison between Unknown and I4
		//IL_220f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2216: Invalid comparison between Unknown and I4
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Invalid comparison between Unknown and I4
		//IL_2218: Unknown result type (might be due to invalid IL or missing references)
		//IL_221f: Invalid comparison between Unknown and I4
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Invalid comparison between Unknown and I4
		//IL_2221: Unknown result type (might be due to invalid IL or missing references)
		//IL_2228: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == (Object)null)
		{
			return;
		}
		CardUI theCardOnMouse = mouse.theCardOnMouse;
		if ((Object)(object)theCardOnMouse == (Object)null)
		{
			return;
		}
		if ((Object)(object)mouse.board != (Object)null && (Object)(object)theCardOnMouse != (Object)null)
		{
			PlantType thePlantType = theCardOnMouse.thePlantType;
			if (mouse.theCardOnMouse.onCardBank)
			{
				mouse.board.UseSun((float)mouse.theCardOnMouse.theSeedCost);
			}
			if (Board.Instance.theMoney >= 2000)
			{
				int num = Random.Range(1, 1001);
				Board.Instance.theMoney = Board.Instance.theMoney - 2000;
				if (num <= 210 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
						})));
						((CardUI)val).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val2 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val2).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 210 && num <= 400 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val3 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val3).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
						})));
						((CardUI)val3).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val4 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val4).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 400 && num <= 540 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val5 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val5).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
						})));
						((CardUI)val5).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val6 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val6).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 540 && num <= 608 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val7 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val7).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.UpdateStarIcon();
						})));
						((CardUI)val7).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val8 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val8).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 680 && num <= 800 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val9 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val9).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
							plant.UpdateStarIcon();
						})));
						((CardUI)val9).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val10 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val10).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 800 && num <= 900 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val11 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val11).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
							plant.UpdateStarIcon();
						})));
						((CardUI)val11).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val12 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val12).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 900 && num <= 950 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val13 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val13).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
							plant.UpdateStarIcon();
						})));
						((CardUI)val13).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val14 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val14).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.OnStarUp();
							plant.starUp = true;
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if (num > 950 && num <= 1000 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val15 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val15).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							//IL_003c: Unknown result type (might be due to invalid IL or missing references)
							plant.attackDamage /= 10;
							PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
							plant.thePlantMaxHealth /= 5;
							plant.thePlantHealth = plant.thePlantMaxHealth;
							plant.SetColor(Color.cyan);
						})));
						((CardUI)val15).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
					else
					{
						DroppedCard val16 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val16).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							//IL_003c: Unknown result type (might be due to invalid IL or missing references)
							plant.attackDamage /= 10;
							PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
							plant.thePlantMaxHealth /= 5;
							plant.thePlantHealth = plant.thePlantMaxHealth;
							plant.SetColor(Color.cyan);
						})));
						InGameText.Instance.ShowText("Enchant complete\nEnough money, spent 2000 coins", 4f, false, -400f);
					}
				}
				if ((int)thePlantType == PlantID)
				{
					if (Board.Instance.theMoney >= 2000)
					{
						Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						Board.Instance.theMoney = Board.Instance.theMoney - 2000;
						InGameText.Instance.ShowText("The Enchanting Table can't be enchanted\nYou're too greedy, double enchant cost this time", 4f, false, -400f);
					}
					else
					{
						Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						Board.Instance.theMoney = 0;
						InGameText.Instance.ShowText("The Enchanting Table can't be enchanted\nYou're too greedy, double enchant cost this time", 4f, false, -400f);
					}
				}
			}
			else if (Board.Instance.theSun >= 2500)
			{
				int num2 = Random.Range(1, 1001);
				Board.Instance.theSun = Board.Instance.theSun - 2500;
				if (num2 <= 210 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val17 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val17).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
						})));
						((CardUI)val17).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val18 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val18).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 210 && num2 <= 400 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val19 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val19).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
						})));
						((CardUI)val19).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val20 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val20).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 400 && num2 <= 540 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val21 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val21).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
						})));
						((CardUI)val21).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val22 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val22).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 540 && num2 <= 608 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val23 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val23).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.UpdateStarIcon();
						})));
						((CardUI)val23).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val24 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val24).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 680 && num2 <= 800 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val25 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val25).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
							plant.UpdateStarIcon();
						})));
						((CardUI)val25).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val26 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val26).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(1, true, false);
							plant.UpgradeEvent(1);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 800 && num2 <= 900 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val27 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val27).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
							plant.UpdateStarIcon();
						})));
						((CardUI)val27).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val28 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val28).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(2, true, false);
							plant.UpgradeEvent(2);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 900 && num2 <= 950 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val29 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val29).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
							plant.UpdateStarIcon();
						})));
						((CardUI)val29).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val30 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val30).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							plant.starUp = true;
							plant.Upgrade(3, true, false);
							plant.UpgradeEvent(3);
							plant.UpdateStarIcon();
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if (num2 > 950 && num2 <= 1000 && (int)thePlantType != PlantID)
				{
					if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
					{
						DroppedCard val31 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val31).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							//IL_003c: Unknown result type (might be due to invalid IL or missing references)
							plant.attackDamage /= 10;
							PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
							plant.thePlantMaxHealth /= 5;
							plant.thePlantHealth = plant.thePlantMaxHealth;
							plant.SetColor(Color.cyan);
						})));
						((CardUI)val31).usedTimes = 2;
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
					else
					{
						DroppedCard val32 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						((CardUI)val32).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
						{
							//IL_003c: Unknown result type (might be due to invalid IL or missing references)
							plant.attackDamage /= 10;
							PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
							plant.thePlantMaxHealth /= 5;
							plant.thePlantHealth = plant.thePlantMaxHealth;
							plant.SetColor(Color.cyan);
						})));
						InGameText.Instance.ShowText("Enchant complete\nNot enough money, spent 2500 sun", 4f, false, -400f);
					}
				}
				if ((int)thePlantType == PlantID)
				{
					if (Board.Instance.theSun >= 2500)
					{
						Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						Board.Instance.theMoney = Board.Instance.theSun - 2500;
						InGameText.Instance.ShowText("The Enchanting Table can't be enchanted\nYou're too greedy, double enchant cost this time", 4f, false, -400f);
					}
					else
					{
						Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
						Board.Instance.theSun = 0;
						InGameText.Instance.ShowText("The Enchanting Table can't be enchanted\nYou're too greedy, double enchant cost this time", 4f, false, -400f);
					}
				}
			}
			else if ((int)thePlantType == 6 || (int)thePlantType == 1018 || (int)thePlantType == 1019 || (int)thePlantType == 1021 || (int)thePlantType == 1022 || (int)thePlantType == 1031 || (int)thePlantType == 1035 || (int)thePlantType == 1036 || (int)thePlantType == 1044 || (int)thePlantType == 1065 || (int)thePlantType == 1152 || (int)thePlantType == 1153 || (int)thePlantType == 1170 || (int)thePlantType == 1183 || (int)thePlantType == 1203 || (int)thePlantType == 1280 || (int)thePlantType == 1281 || (int)thePlantType == 1301 || (int)thePlantType == 1349 || (int)thePlantType == 908 || (int)thePlantType == 929 || (int)thePlantType == 952 || (int)thePlantType == 19 || (int)thePlantType == 358 || (int)thePlantType == 359 || (int)thePlantType == 1370)
			{
				DroppedCard val33 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
				((CardUI)val33).usedTimes = 2;
				InGameText.Instance.ShowText("Enchant failed, not enough money or sun", 4f, false, -400f);
			}
			else
			{
				Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), thePlantType, 0);
				InGameText.Instance.ShowText("Enchant failed, not enough money or sun", 4f, false, -400f);
			}
		}
		theCardOnMouse.CD = 0f;
		theCardOnMouse.UseOnce();
		theCardOnMouse.PutDown();
		if ((Object)(object)mouse.theItemOnMouse != (Object)null)
		{
			Object.Destroy((Object)(object)mouse.theItemOnMouse);
		}
		mouse.ClearItemOnMouse(false);
	}

	public static void text(Plant plant)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DroppedCard val = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), (PlantType)6, 0);
		((CardUI)val).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant val2) =>
		{
		})));
		string text = ((CardUI)val).maxUsedTimes.ToString();
		InGameText.Instance.ShowText(text, 4f, false, -400f);
	}

	public static void text2(Plant plant)
	{
		InGameText.Instance.ShowText("Token fee of 500 coins to show the enchant range\nPlants in the seed bank and dropped cards; enchanted cards drop as cards", 2f, false, -400f);
	}

	public static void Enchant()
	{
	}
}
