// ===== cSoccerEngine$$inPenaltyArea @ 0x1092a30 =====

void cSoccerEngine__inPenaltyArea(ulong param_1)

{
  uint uVar1;
  ushort uVar2;
  int iVar3;
  long in_x9;
  undefined1 in_w10;
  uint unaff_w19;
  long unaff_x20;
  uint unaff_w21;
  long unaff_x22;
  long unaff_x23;
  long unaff_x24;
  undefined8 uVar4;
  uint unaff_w28;
  long in_stack_00000000;
  ulong in_stack_00000008;
  
code_r0x01092a30:
  *(undefined1 *)(in_x9 + param_1) = in_w10;
code_r0x01092a34:
  if (*(long **)(unaff_x20 + 8) == *(long **)(unaff_x20 + 0x10)) {
    func_0x010925ec();
  }
  else {
    **(long **)(unaff_x20 + 8) = unaff_x24;
    *(long *)(unaff_x20 + 8) = *(long *)(unaff_x20 + 8) + 8;
  }
code_r0x01092a6c:
  unaff_x24 = func_0x010988c0();
  if (unaff_x24 == 0) {
    return;
  }
  uVar2 = *(ushort *)(unaff_x24 + 0x44);
  if ((uVar2 >> 0xc & 1) != 0) goto code_r0x010929b8;
  goto code_r0x010929e0;
code_r0x010929b8:
  uVar4 = *(undefined8 *)(unaff_x24 + 0x10);
  iVar3 = func_0x00e8a2f0(uVar4);
  if ((iVar3 == 0) || (iVar3 = func_0x00e8a2f0(uVar4,&UNK_03000f23), iVar3 == 0))
  goto code_r0x01092a6c;
code_r0x010929e0:
  uVar1 = unaff_w19;
  if ((uVar2 & 7) != 6) {
    uVar1 = unaff_w28;
  }
  if (((uVar1 & unaff_w21) == 0) || (unaff_x23 != unaff_x22 && (uVar2 & 7) == 1))
  goto code_r0x01092a6c;
  if ((uVar2 >> 4 & 1) == 0) {
    if ((unaff_w21 >> 2 & 1) == 0) goto code_r0x01092a6c;
  }
  else if ((in_stack_00000008 & 0x100000000) != 0) goto code_r0x01092a6c;
  if ((uVar2 >> 6 & 1) != 0) {
    param_1 = (ulong)*(ushort *)(unaff_x24 + 0x48);
    if (*(char *)(in_stack_00000000 + param_1) == '\0') {
      in_w10 = 1;
      in_x9 = in_stack_00000000;
      goto code_r0x01092a30;
    }
    goto code_r0x01092a6c;
  }
  goto code_r0x01092a34;
}



// ===== cSoccerEngine$$.ctor @ 0x109bce4 =====

/* WARNING: Possible PIC construction at 0x0109bda8: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0109bdac) */

void cSoccerEngine___ctor(long param_1)

{
  long lVar1;
  int iVar2;
  undefined1 *puVar3;
  long lVar4;
  undefined8 *puVar5;
  long lVar6;
  uint uVar7;
  ulong uVar8;
  ulong *unaff_x19;
  long unaff_x20;
  long unaff_x22;
  long unaff_x23;
  undefined8 unaff_x24;
  undefined8 unaff_x25;
  ulong unaff_x26;
  long unaff_x27;
  ulong unaff_x28;
  long in_stack_00000000;
  ulong *in_stack_00000010;
  long in_stack_00000018;
  undefined1 *in_stack_00000020;
  undefined *in_stack_00000028;
  undefined1 uStack0000000000000030;
  
  func_0x01095a88();
  puVar3 = &uStack0000000000000030;
  lVar1 = 0;
code_r0x0109bd0c:
  lVar6 = lVar1;
  *(ulong *)(puVar3 + -0x60) = unaff_x28;
  *(long *)(puVar3 + -0x58) = unaff_x27;
  *(ulong *)(puVar3 + -0x50) = unaff_x26;
  *(undefined8 *)(puVar3 + -0x48) = unaff_x25;
  *(undefined8 *)(puVar3 + -0x40) = unaff_x24;
  *(long *)(puVar3 + -0x38) = unaff_x23;
  *(long *)(puVar3 + -0x30) = unaff_x22;
  *(long *)(puVar3 + -0x28) = in_stack_00000000;
  *(ulong **)(puVar3 + -0x20) = in_stack_00000010;
  *(long *)(puVar3 + -0x18) = in_stack_00000018;
  *(undefined1 **)(puVar3 + -0x10) = in_stack_00000020;
  *(undefined **)(puVar3 + -8) = in_stack_00000028;
  in_stack_00000020 = puVar3 + -0x10;
  if (param_1 != 0) {
    unaff_x24 = 0x110;
    unaff_x25 = 1;
    unaff_x22 = param_1;
    do {
      if (*(short *)(unaff_x22 + 0x11c) != 0) {
        unaff_x27 = 0;
        unaff_x28 = 0;
        do {
          lVar1 = *(long *)(unaff_x22 + 0x80) + unaff_x27;
          if ((*(ushort *)(*(long *)(lVar1 + 8) + 8) & 0x110) == 0) {
            iVar2 = *(int *)(lVar1 + 0x18);
            puVar5 = (undefined8 *)func_0x010b105c();
            uVar7 = (uint)*(byte *)((long)puVar5 + 10);
            if (uVar7 < 0x1f) {
              unaff_x26 = iVar2 + lVar6;
              if ((1 << (ulong)(uVar7 & 0x1f) & 0x701c4000U) == 0) {
                if (uVar7 != 0x11) {
                  if (*(byte *)((long)puVar5 + 10) != 0x15) goto code_r0x0109be20;
                  lVar4 = func_0x0109f2e0(*(undefined4 *)*puVar5);
                  if ((*(byte *)(lVar4 + 0x12e) >> 1 & 1) == 0) goto code_r0x0109bdf4;
                }
                param_1 = func_0x01097d28(*(undefined8 *)(lVar1 + 8),1);
                func_0x01095a88();
                if ((*(byte *)(param_1 + 0x12e) >> 5 & 1) != 0) {
                  in_stack_00000028 = &UNK_0109bdac;
                  puVar3 = puVar3 + -0x60;
                  lVar1 = unaff_x26 - 0x10;
                  in_stack_00000018 = lVar6;
                  in_stack_00000010 = unaff_x19;
                  in_stack_00000000 = unaff_x20;
                  unaff_x23 = param_1;
                  goto code_r0x0109bd0c;
                }
              }
              else {
code_r0x0109bdf4:
                uVar8 = unaff_x26 >> 6 & 0x3fffffffffffff8;
                *(ulong *)(unaff_x20 + uVar8) =
                     *(ulong *)(unaff_x20 + uVar8) | 1L << (unaff_x26 >> 3 & 0x3f);
                uVar8 = unaff_x26 >> 3;
                if (unaff_x26 >> 3 <= *unaff_x19) {
                  uVar8 = *unaff_x19;
                }
                *unaff_x19 = uVar8;
              }
            }
          }
code_r0x0109be20:
          unaff_x28 = unaff_x28 + 1;
          unaff_x27 = unaff_x27 + 0x20;
        } while (unaff_x28 < *(ushort *)(unaff_x22 + 0x11c));
      }
      unaff_x22 = *(long *)(unaff_x22 + 0x58);
    } while (unaff_x22 != 0);
  }
  return;
}



// ===== cSoccerEngine$$createPlaces @ 0x109c100 =====

undefined8 cSoccerEngine__createPlaces(void)

{
  ulong uVar1;
  byte *pbVar2;
  bool bVar3;
  undefined8 uVar4;
  byte *unaff_x19;
  long unaff_x29;
  undefined8 uStack0000000000000008;
  ulong in_stack_00000010;
  undefined8 uStack0000000000000018;
  ulong in_stack_00000020;
  undefined8 uStack0000000000000028;
  ulong in_stack_00000030;
  
  uVar4 = func_0x00e89aa0();
  func_0x0107db10(unaff_x29 + -0x28,&uStack0000000000000028,uVar4);
  func_0x00e8a9d0(&uStack0000000000000028,&UNK_02ffd7d0,*(undefined2 *)(unaff_x19 + 0x9e));
  uVar4 = func_0x00e89aa0(&uStack0000000000000028);
  func_0x0107db10(unaff_x29 + -0x28,&uStack0000000000000028,uVar4);
  uVar1 = (ulong)(unaff_x19[0x48] >> 1);
  if ((unaff_x19[0x48] & 1) != 0) {
    uVar1 = *(ulong *)(unaff_x19 + 0x50);
  }
  if (uVar1 == 0) {
    func_0x0107db10(unaff_x29 + -0x28,&UNK_0305c742,0x22);
  }
  else {
    func_0x0107db10(unaff_x29 + -0x28,&UNK_0305c385,10);
    uVar1 = *(ulong *)(unaff_x19 + 0x50);
    pbVar2 = *(byte **)(unaff_x19 + 0x58);
    if ((unaff_x19[0x48] & 1) == 0) {
      pbVar2 = unaff_x19 + 0x49;
      uVar1 = (ulong)(unaff_x19[0x48] >> 1);
    }
    func_0x0107db10(unaff_x29 + -0x28,pbVar2,uVar1);
    func_0x0107db10(unaff_x29 + -0x28,&UNK_0305c753,0x11);
  }
  pbVar2 = &UNK_0306143e;
  if (unaff_x19[0x78] != 0) {
    pbVar2 = unaff_x19 + 0x78;
  }
  uVar4 = func_0x00e89aa0(pbVar2);
  func_0x0107db10(unaff_x29 + -0x28,pbVar2,uVar4);
  in_stack_00000030 = *(ulong *)(unaff_x19 + 8);
  uStack0000000000000028 = *(byte **)(unaff_x19 + 0x10);
  if ((*unaff_x19 & 1) == 0) {
    uStack0000000000000028 = unaff_x19 + 1;
    in_stack_00000030 = (ulong)(*unaff_x19 >> 1);
  }
  bVar3 = (unaff_x19[0x18] & 1) != 0;
  uStack0000000000000018 = unaff_x19 + 0x19;
  if (bVar3) {
    uStack0000000000000018 = *(byte **)(unaff_x19 + 0x28);
  }
  in_stack_00000020 = (ulong)(unaff_x19[0x18] >> 1);
  if (bVar3) {
    in_stack_00000020 = *(ulong *)(unaff_x19 + 0x20);
  }
  in_stack_00000010 = (ulong)(*(byte *)(unaff_x29 + -0x28) >> 1);
  uStack0000000000000008 = unaff_x29 - 0x28U | 1;
  if ((*(byte *)(unaff_x29 + -0x28) & 1) != 0) {
    in_stack_00000010 = *(ulong *)(unaff_x29 + -0x20);
    uStack0000000000000008 = *(ulong *)(unaff_x29 + -0x18);
  }
  uVar4 = func_0x0109e3e0(&uStack0000000000000028,&uStack0000000000000018,&uStack0000000000000008);
  if ((*(byte *)(unaff_x29 + -0x28) & 1) != 0) {
    func_0x00e89c90(*(undefined8 *)(unaff_x29 + -0x18));
  }
  return uVar4;
}



// ===== cSoccerEngine$$GetRandomCelebration @ 0x109ca50 =====

undefined8
cSoccerEngine__GetRandomCelebration(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined4 *extraout_x1;
  long unaff_x29;
  
  func_0x00e89c90(*(undefined8 *)(unaff_x29 + -0x38));
  func_0x00e8b210();
  *extraout_x1 = 0;
  *param_3 = 0;
  return 0;
}



// ===== cSoccerEngine$$GetRandomFlourish @ 0x109cb74 =====

int cSoccerEngine__GetRandomFlourish(code *param_1)

{
  char cVar1;
  bool bVar2;
  int iVar3;
  undefined8 *unaff_x19;
  long *unaff_x20;
  long *in_stack_00000008;
  long *in_stack_00000018;
  
  iVar3 = (*param_1)();
  (**(code **)(*in_stack_00000008 + 0x10))(in_stack_00000008);
  if (-1 < iVar3) {
    do {
      if (*unaff_x20 != 0) {
        ClearExclusiveLocal();
        DataMemoryBarrier(2,3);
        (**(code **)(*in_stack_00000018 + 0x10))();
        in_stack_00000018 = (long *)*unaff_x20;
        goto code_r0x0109cb2c;
      }
      cVar1 = '\x01';
      bVar2 = (bool)ExclusiveMonitorPass(unaff_x20,0x10);
      if (bVar2) {
        *unaff_x20 = (long)in_stack_00000018;
        cVar1 = ExclusiveMonitorsStatus();
      }
    } while (cVar1 != '\0');
    DataMemoryBarrier(2,3);
code_r0x0109cb2c:
    iVar3 = 0;
    *unaff_x19 = in_stack_00000018;
  }
  return iVar3;
}



// ===== cSoccerEngine$$GetRandomBackgroundFlourish @ 0x109cc8c =====

void cSoccerEngine__GetRandomBackgroundFlourish(void)

{
  int iVar1;
  long *in_stack_00000008;
  
  iVar1 = func_0x0109cb04();
  if (-1 < iVar1) {
    (**(code **)(*in_stack_00000008 + 0x20))();
  }
  return;
}



// ===== cSoccerEngine$$otherTeam @ 0x109cda4 =====

void cSoccerEngine__otherTeam(long *param_1)

{
  (**(code **)(*param_1 + 0x28))();
  return;
}



// ===== cSoccerEngine$$isOnPitch @ 0x109ce10 =====

void cSoccerEngine__isOnPitch(void)

{
  int iVar1;
  long *in_stack_00000008;
  
  iVar1 = func_0x0109cb04();
  if (-1 < iVar1) {
    (**(code **)(*in_stack_00000008 + 0x28))();
  }
  return;
}



// ===== cSoccerEngine$$.cctor @ 0x109ce7c =====

void cSoccerEngine___cctor(int param_1)

{
  long *in_stack_00000008;
  
  if (-1 < param_1) {
    (**(code **)(*in_stack_00000008 + 0x30))();
  }
  return;
}



// EngineQuick$$IsTimeUsed @ 0x14e99bc  -- DECOMPILE FAILED

// EngineQuick$$IsPlyOnPitch @ 0x14e99c8  -- DECOMPILE FAILED

// EngineQuick$$GetGoalScorer @ 0x14e9b54  -- DECOMPILE FAILED

// EngineQuick$$GetGoalAssist @ 0x14e9d74  -- DECOMPILE FAILED

// ===== EngineQuick$$GetOwnGoalScorer @ 0x14e9fa4 =====

/* WARNING: Possible PIC construction at 0x011f16ec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f1e4c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f1e74: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f1f10: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3324: Changing call to branch */
/* WARNING: Possible PIC construction at 0x02413910: Changing call to branch */
/* WARNING: Possible PIC construction at 0x02413980: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f375c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f383c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f387c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f38bc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f38e4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f45dc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4a88: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4be0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f418c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f41cc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4284: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4384: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3fec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f407c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f40bc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f39ec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3a30: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3a70: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3b24: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3d2c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3d88: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3de8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3e88: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3f48: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3f70: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4414: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f44dc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f451c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f455c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f4584: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2194: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f24ac: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011db764: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dbdf4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dbf20: Changing call to branch */
/* WARNING: Possible PIC construction at 0x021785f8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dc184: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dc2ec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dcb60: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011db988: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dbb78: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f280c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dd57c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dd628: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dd800: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dd894: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011dd8ec: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2f5c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2f8c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3010: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3154: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3230: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3088: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f3118: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f326c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f28cc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f22b4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2af4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2c5c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x011f2b7c: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x011f2c60) */
/* WARNING: Removing unreachable block (ram,0x011f2c68) */
/* WARNING: Removing unreachable block (ram,0x011f2c80) */
/* WARNING: Removing unreachable block (ram,0x011f2c90) */
/* WARNING: Removing unreachable block (ram,0x011f2af8) */
/* WARNING: Removing unreachable block (ram,0x011f22b8) */
/* WARNING: Removing unreachable block (ram,0x011f28d0) */
/* WARNING: Removing unreachable block (ram,0x011f3270) */
/* WARNING: Removing unreachable block (ram,0x011f3278) */
/* WARNING: Removing unreachable block (ram,0x011f311c) */
/* WARNING: Removing unreachable block (ram,0x011f3124) */
/* WARNING: Removing unreachable block (ram,0x011f3280) */
/* WARNING: Removing unreachable block (ram,0x011f3288) */
/* WARNING: Removing unreachable block (ram,0x011f3294) */
/* WARNING: Removing unreachable block (ram,0x011f308c) */
/* WARNING: Removing unreachable block (ram,0x011f3094) */
/* WARNING: Removing unreachable block (ram,0x011f30a4) */
/* WARNING: Removing unreachable block (ram,0x011f30b0) */
/* WARNING: Removing unreachable block (ram,0x011f3158) */
/* WARNING: Removing unreachable block (ram,0x011f3164) */
/* WARNING: Removing unreachable block (ram,0x011f316c) */
/* WARNING: Removing unreachable block (ram,0x011f3170) */
/* WARNING: Removing unreachable block (ram,0x011f3194) */
/* WARNING: Removing unreachable block (ram,0x011f319c) */
/* WARNING: Removing unreachable block (ram,0x011f31a8) */
/* WARNING: Removing unreachable block (ram,0x011f31b4) */
/* WARNING: Removing unreachable block (ram,0x011f31cc) */
/* WARNING: Removing unreachable block (ram,0x011f31d4) */
/* WARNING: Removing unreachable block (ram,0x011f31d8) */
/* WARNING: Removing unreachable block (ram,0x011f3200) */
/* WARNING: Removing unreachable block (ram,0x011f3204) */
/* WARNING: Removing unreachable block (ram,0x011f3234) */
/* WARNING: Removing unreachable block (ram,0x011f3208) */
/* WARNING: Removing unreachable block (ram,0x011f3210) */
/* WARNING: Removing unreachable block (ram,0x011f3228) */
/* WARNING: Removing unreachable block (ram,0x011f3014) */
/* WARNING: Removing unreachable block (ram,0x011f301c) */
/* WARNING: Removing unreachable block (ram,0x011f2f90) */
/* WARNING: Removing unreachable block (ram,0x011f2f9c) */
/* WARNING: Removing unreachable block (ram,0x011f2fb4) */
/* WARNING: Removing unreachable block (ram,0x011f2fcc) */
/* WARNING: Removing unreachable block (ram,0x011f3028) */
/* WARNING: Removing unreachable block (ram,0x011f3034) */
/* WARNING: Removing unreachable block (ram,0x011f303c) */
/* WARNING: Removing unreachable block (ram,0x011f3040) */
/* WARNING: Removing unreachable block (ram,0x011f3054) */
/* WARNING: Removing unreachable block (ram,0x011f3130) */
/* WARNING: Removing unreachable block (ram,0x011f3138) */
/* WARNING: Removing unreachable block (ram,0x011f3140) */
/* WARNING: Removing unreachable block (ram,0x011f314c) */
/* WARNING: Removing unreachable block (ram,0x011f3150) */
/* WARNING: Removing unreachable block (ram,0x011f3064) */
/* WARNING: Removing unreachable block (ram,0x011f3074) */
/* WARNING: Removing unreachable block (ram,0x011f3080) */
/* WARNING: Removing unreachable block (ram,0x011f2fdc) */
/* WARNING: Removing unreachable block (ram,0x011f2fe4) */
/* WARNING: Removing unreachable block (ram,0x011f2ffc) */
/* WARNING: Removing unreachable block (ram,0x011f3008) */
/* WARNING: Removing unreachable block (ram,0x011f2f60) */
/* WARNING: Removing unreachable block (ram,0x011f2f68) */
/* WARNING: Removing unreachable block (ram,0x011f2f78) */
/* WARNING: Removing unreachable block (ram,0x011f2f84) */
/* WARNING: Removing unreachable block (ram,0x011f2f88) */
/* WARNING: Removing unreachable block (ram,0x011dd8f0) */
/* WARNING: Removing unreachable block (ram,0x011dd8f8) */
/* WARNING: Removing unreachable block (ram,0x011dd898) */
/* WARNING: Removing unreachable block (ram,0x011dd8a4) */
/* WARNING: Removing unreachable block (ram,0x011dd8ac) */
/* WARNING: Removing unreachable block (ram,0x011dd8b4) */
/* WARNING: Removing unreachable block (ram,0x011dd8bc) */
/* WARNING: Removing unreachable block (ram,0x011dd8d8) */
/* WARNING: Removing unreachable block (ram,0x011dd8e4) */
/* WARNING: Removing unreachable block (ram,0x011dd8dc) */
/* WARNING: Removing unreachable block (ram,0x011dd804) */
/* WARNING: Removing unreachable block (ram,0x011dd80c) */
/* WARNING: Removing unreachable block (ram,0x011dd884) */
/* WARNING: Removing unreachable block (ram,0x011dd820) */
/* WARNING: Removing unreachable block (ram,0x011dd82c) */
/* WARNING: Removing unreachable block (ram,0x011dd834) */
/* WARNING: Removing unreachable block (ram,0x011dd83c) */
/* WARNING: Removing unreachable block (ram,0x011dd858) */
/* WARNING: Removing unreachable block (ram,0x011dd860) */
/* WARNING: Removing unreachable block (ram,0x011dd868) */
/* WARNING: Removing unreachable block (ram,0x011dd88c) */
/* WARNING: Removing unreachable block (ram,0x011dd880) */
/* WARNING: Removing unreachable block (ram,0x011dd580) */
/* WARNING: Removing unreachable block (ram,0x011dd588) */
/* WARNING: Removing unreachable block (ram,0x011dd598) */
/* WARNING: Removing unreachable block (ram,0x011f2810) */
/* WARNING: Removing unreachable block (ram,0x011dbb7c) */
/* WARNING: Removing unreachable block (ram,0x011db98c) */
/* WARNING: Removing unreachable block (ram,0x011db9a0) */
/* WARNING: Removing unreachable block (ram,0x011db9c8) */
/* WARNING: Removing unreachable block (ram,0x011db9d0) */
/* WARNING: Removing unreachable block (ram,0x011db9d8) */
/* WARNING: Removing unreachable block (ram,0x011dba28) */
/* WARNING: Removing unreachable block (ram,0x011dba30) */
/* WARNING: Removing unreachable block (ram,0x011dba34) */
/* WARNING: Removing unreachable block (ram,0x011dba48) */
/* WARNING: Removing unreachable block (ram,0x011dba80) */
/* WARNING: Removing unreachable block (ram,0x011dbaac) */
/* WARNING: Removing unreachable block (ram,0x011dbac0) */
/* WARNING: Removing unreachable block (ram,0x011dbb34) */
/* WARNING: Removing unreachable block (ram,0x011dcb64) */
/* WARNING: Removing unreachable block (ram,0x011dcb94) */
/* WARNING: Removing unreachable block (ram,0x011dcbc4) */
/* WARNING: Removing unreachable block (ram,0x011dcbf4) */
/* WARNING: Removing unreachable block (ram,0x011dcc14) */
/* WARNING: Removing unreachable block (ram,0x011dcc28) */
/* WARNING: Removing unreachable block (ram,0x011dcc44) */
/* WARNING: Removing unreachable block (ram,0x011dcc5c) */
/* WARNING: Removing unreachable block (ram,0x011dcc70) */
/* WARNING: Removing unreachable block (ram,0x011dcc8c) */
/* WARNING: Removing unreachable block (ram,0x011dcc9c) */
/* WARNING: Removing unreachable block (ram,0x011dccb8) */
/* WARNING: Removing unreachable block (ram,0x011dccac) */
/* WARNING: Removing unreachable block (ram,0x011dccc0) */
/* WARNING: Removing unreachable block (ram,0x011dccd0) */
/* WARNING: Removing unreachable block (ram,0x011dc2f0) */
/* WARNING: Removing unreachable block (ram,0x011dc2f8) */
/* WARNING: Removing unreachable block (ram,0x011dc314) */
/* WARNING: Removing unreachable block (ram,0x011dc324) */
/* WARNING: Removing unreachable block (ram,0x011dc33c) */
/* WARNING: Removing unreachable block (ram,0x011dc368) */
/* WARNING: Removing unreachable block (ram,0x011dc370) */
/* WARNING: Removing unreachable block (ram,0x011dc378) */
/* WARNING: Removing unreachable block (ram,0x011dc3c0) */
/* WARNING: Removing unreachable block (ram,0x011dc3d0) */
/* WARNING: Removing unreachable block (ram,0x011dc430) */
/* WARNING: Removing unreachable block (ram,0x011dc438) */
/* WARNING: Removing unreachable block (ram,0x011dc43c) */
/* WARNING: Removing unreachable block (ram,0x011dc47c) */
/* WARNING: Removing unreachable block (ram,0x011dc4a0) */
/* WARNING: Removing unreachable block (ram,0x011dc4a4) */
/* WARNING: Removing unreachable block (ram,0x011dc4b8) */
/* WARNING: Removing unreachable block (ram,0x011dc4c0) */
/* WARNING: Removing unreachable block (ram,0x011dc4c4) */
/* WARNING: Removing unreachable block (ram,0x011dc510) */
/* WARNING: Removing unreachable block (ram,0x011dc514) */
/* WARNING: Removing unreachable block (ram,0x011dc51c) */
/* WARNING: Removing unreachable block (ram,0x011dc524) */
/* WARNING: Removing unreachable block (ram,0x011dc4ec) */
/* WARNING: Removing unreachable block (ram,0x011dc4f0) */
/* WARNING: Removing unreachable block (ram,0x011dc4f8) */
/* WARNING: Removing unreachable block (ram,0x011dc500) */
/* WARNING: Removing unreachable block (ram,0x011dc530) */
/* WARNING: Removing unreachable block (ram,0x011dc558) */
/* WARNING: Removing unreachable block (ram,0x011dc560) */
/* WARNING: Removing unreachable block (ram,0x011dc568) */
/* WARNING: Removing unreachable block (ram,0x011dc594) */
/* WARNING: Removing unreachable block (ram,0x011dc5b8) */
/* WARNING: Removing unreachable block (ram,0x011dc5c0) */
/* WARNING: Removing unreachable block (ram,0x011dc5c8) */
/* WARNING: Removing unreachable block (ram,0x011dc5f8) */
/* WARNING: Removing unreachable block (ram,0x011dc600) */
/* WARNING: Removing unreachable block (ram,0x011dc614) */
/* WARNING: Removing unreachable block (ram,0x011dc620) */
/* WARNING: Removing unreachable block (ram,0x011dc638) */
/* WARNING: Removing unreachable block (ram,0x011dc640) */
/* WARNING: Removing unreachable block (ram,0x011dc644) */
/* WARNING: Removing unreachable block (ram,0x011dc6b0) */
/* WARNING: Removing unreachable block (ram,0x011dc6b8) */
/* WARNING: Removing unreachable block (ram,0x011dc6c4) */
/* WARNING: Removing unreachable block (ram,0x011dc724) */
/* WARNING: Removing unreachable block (ram,0x011dc6cc) */
/* WARNING: Removing unreachable block (ram,0x011dc6ec) */
/* WARNING: Removing unreachable block (ram,0x011dc6f8) */
/* WARNING: Removing unreachable block (ram,0x011dc700) */
/* WARNING: Removing unreachable block (ram,0x011dc704) */
/* WARNING: Removing unreachable block (ram,0x011dc734) */
/* WARNING: Removing unreachable block (ram,0x011dc740) */
/* WARNING: Removing unreachable block (ram,0x011dc748) */
/* WARNING: Removing unreachable block (ram,0x011dc754) */
/* WARNING: Removing unreachable block (ram,0x011dc75c) */
/* WARNING: Removing unreachable block (ram,0x011dc760) */
/* WARNING: Removing unreachable block (ram,0x011dc698) */
/* WARNING: Removing unreachable block (ram,0x011dc780) */
/* WARNING: Removing unreachable block (ram,0x011dc790) */
/* WARNING: Removing unreachable block (ram,0x011dc798) */
/* WARNING: Removing unreachable block (ram,0x011dc79c) */
/* WARNING: Removing unreachable block (ram,0x011dc7ac) */
/* WARNING: Removing unreachable block (ram,0x011dc7b8) */
/* WARNING: Removing unreachable block (ram,0x011dc7c0) */
/* WARNING: Removing unreachable block (ram,0x011dc7c4) */
/* WARNING: Removing unreachable block (ram,0x011dc7e0) */
/* WARNING: Removing unreachable block (ram,0x011dc7e8) */
/* WARNING: Removing unreachable block (ram,0x011dc7f0) */
/* WARNING: Removing unreachable block (ram,0x011dc7f4) */
/* WARNING: Removing unreachable block (ram,0x011dc7f8) */
/* WARNING: Removing unreachable block (ram,0x011dc804) */
/* WARNING: Removing unreachable block (ram,0x011dc80c) */
/* WARNING: Removing unreachable block (ram,0x011dc810) */
/* WARNING: Removing unreachable block (ram,0x011dc82c) */
/* WARNING: Removing unreachable block (ram,0x011dc844) */
/* WARNING: Removing unreachable block (ram,0x011dc84c) */
/* WARNING: Removing unreachable block (ram,0x011dc850) */
/* WARNING: Removing unreachable block (ram,0x011dcd0c) */
/* WARNING: Removing unreachable block (ram,0x011dc864) */
/* WARNING: Removing unreachable block (ram,0x011dc870) */
/* WARNING: Removing unreachable block (ram,0x011dc874) */
/* WARNING: Removing unreachable block (ram,0x011dc878) */
/* WARNING: Removing unreachable block (ram,0x011dc87c) */
/* WARNING: Removing unreachable block (ram,0x011dc888) */
/* WARNING: Removing unreachable block (ram,0x011dc890) */
/* WARNING: Removing unreachable block (ram,0x011dc894) */
/* WARNING: Removing unreachable block (ram,0x011dc8b0) */
/* WARNING: Removing unreachable block (ram,0x011dc8b4) */
/* WARNING: Removing unreachable block (ram,0x011dc8c8) */
/* WARNING: Removing unreachable block (ram,0x011dc8d0) */
/* WARNING: Removing unreachable block (ram,0x011dc8d8) */
/* WARNING: Removing unreachable block (ram,0x011dc8e8) */
/* WARNING: Removing unreachable block (ram,0x011dc8f4) */
/* WARNING: Removing unreachable block (ram,0x011dc8fc) */
/* WARNING: Removing unreachable block (ram,0x011dc900) */
/* WARNING: Removing unreachable block (ram,0x011dc91c) */
/* WARNING: Removing unreachable block (ram,0x011dc920) */
/* WARNING: Removing unreachable block (ram,0x011dc934) */
/* WARNING: Removing unreachable block (ram,0x011dc93c) */
/* WARNING: Removing unreachable block (ram,0x011dc948) */
/* WARNING: Removing unreachable block (ram,0x011dc950) */
/* WARNING: Removing unreachable block (ram,0x011dc954) */
/* WARNING: Removing unreachable block (ram,0x011dc970) */
/* WARNING: Removing unreachable block (ram,0x011dc984) */
/* WARNING: Removing unreachable block (ram,0x011dc98c) */
/* WARNING: Removing unreachable block (ram,0x011dc99c) */
/* WARNING: Removing unreachable block (ram,0x011dc9a0) */
/* WARNING: Removing unreachable block (ram,0x011dc9ac) */
/* WARNING: Removing unreachable block (ram,0x011dc9b4) */
/* WARNING: Removing unreachable block (ram,0x011dc9b8) */
/* WARNING: Removing unreachable block (ram,0x011dc9d4) */
/* WARNING: Removing unreachable block (ram,0x011dca0c) */
/* WARNING: Removing unreachable block (ram,0x011dca14) */
/* WARNING: Removing unreachable block (ram,0x011dca18) */
/* WARNING: Removing unreachable block (ram,0x011dca2c) */
/* WARNING: Removing unreachable block (ram,0x011dca58) */
/* WARNING: Removing unreachable block (ram,0x011dca90) */
/* WARNING: Removing unreachable block (ram,0x011dca98) */
/* WARNING: Removing unreachable block (ram,0x011dca9c) */
/* WARNING: Removing unreachable block (ram,0x011dcad4) */
/* WARNING: Removing unreachable block (ram,0x011dcadc) */
/* WARNING: Removing unreachable block (ram,0x011dcae0) */
/* WARNING: Removing unreachable block (ram,0x011dcb04) */
/* WARNING: Removing unreachable block (ram,0x011dcb20) */
/* WARNING: Removing unreachable block (ram,0x011dcb34) */
/* WARNING: Removing unreachable block (ram,0x011dc188) */
/* WARNING: Removing unreachable block (ram,0x011dc1b0) */
/* WARNING: Removing unreachable block (ram,0x011dc1f4) */
/* WARNING: Removing unreachable block (ram,0x011dc20c) */
/* WARNING: Removing unreachable block (ram,0x011dc228) */
/* WARNING: Removing unreachable block (ram,0x011dc230) */
/* WARNING: Removing unreachable block (ram,0x011dc234) */
/* WARNING: Removing unreachable block (ram,0x011dc258) */
/* WARNING: Removing unreachable block (ram,0x011dc260) */
/* WARNING: Removing unreachable block (ram,0x011dc26c) */
/* WARNING: Removing unreachable block (ram,0x011dc278) */
/* WARNING: Removing unreachable block (ram,0x011dc280) */
/* WARNING: Removing unreachable block (ram,0x011dc2ac) */
/* WARNING: Removing unreachable block (ram,0x011dc2b4) */
/* WARNING: Removing unreachable block (ram,0x011dcd14) */
/* WARNING: Removing unreachable block (ram,0x011dc2e4) */
/* WARNING: Removing unreachable block (ram,0x011dc18c) */
/* WARNING: Removing unreachable block (ram,0x021785fc) */
/* WARNING: Removing unreachable block (ram,0x02178658) */
/* WARNING: Removing unreachable block (ram,0x02178670) */
/* WARNING: Removing unreachable block (ram,0x02178860) */
/* WARNING: Removing unreachable block (ram,0x02178678) */
/* WARNING: Removing unreachable block (ram,0x021786b8) */
/* WARNING: Removing unreachable block (ram,0x021786d0) */
/* WARNING: Removing unreachable block (ram,0x021786e0) */
/* WARNING: Removing unreachable block (ram,0x021786f0) */
/* WARNING: Removing unreachable block (ram,0x021786fc) */
/* WARNING: Removing unreachable block (ram,0x02178728) */
/* WARNING: Removing unreachable block (ram,0x02178708) */
/* WARNING: Removing unreachable block (ram,0x02178718) */
/* WARNING: Removing unreachable block (ram,0x02178734) */
/* WARNING: Removing unreachable block (ram,0x021787f8) */
/* WARNING: Removing unreachable block (ram,0x02178744) */
/* WARNING: Removing unreachable block (ram,0x02178754) */
/* WARNING: Removing unreachable block (ram,0x02178760) */
/* WARNING: Removing unreachable block (ram,0x0217878c) */
/* WARNING: Removing unreachable block (ram,0x0217876c) */
/* WARNING: Removing unreachable block (ram,0x0217877c) */
/* WARNING: Removing unreachable block (ram,0x0217879c) */
/* WARNING: Removing unreachable block (ram,0x021787ac) */
/* WARNING: Removing unreachable block (ram,0x021787c4) */
/* WARNING: Removing unreachable block (ram,0x02178898) */
/* WARNING: Removing unreachable block (ram,0x0217889c) */
/* WARNING: Removing unreachable block (ram,0x021787d8) */
/* WARNING: Removing unreachable block (ram,0x021788a0) */
/* WARNING: Removing unreachable block (ram,0x021788a4) */
/* WARNING: Removing unreachable block (ram,0x021788a8) */
/* WARNING: Removing unreachable block (ram,0x021788ac) */
/* WARNING: Removing unreachable block (ram,0x021788d0) */
/* WARNING: Removing unreachable block (ram,0x021788e8) */
/* WARNING: Removing unreachable block (ram,0x021788d8) */
/* WARNING: Removing unreachable block (ram,0x021787fc) */
/* WARNING: Removing unreachable block (ram,0x02178814) */
/* WARNING: Removing unreachable block (ram,0x02178828) */
/* WARNING: Removing unreachable block (ram,0x02178834) */
/* WARNING: Removing unreachable block (ram,0x02178868) */
/* WARNING: Removing unreachable block (ram,0x02178840) */
/* WARNING: Removing unreachable block (ram,0x02178850) */
/* WARNING: Removing unreachable block (ram,0x02178874) */
/* WARNING: Removing unreachable block (ram,0x02178880) */
/* WARNING: Removing unreachable block (ram,0x02178884) */
/* WARNING: Removing unreachable block (ram,0x021787dc) */
/* WARNING: Removing unreachable block (ram,0x011dbf24) */
/* WARNING: Removing unreachable block (ram,0x011dbf60) */
/* WARNING: Removing unreachable block (ram,0x026237dc) */
/* WARNING: Removing unreachable block (ram,0x02623824) */
/* WARNING: Removing unreachable block (ram,0x02623838) */
/* WARNING: Removing unreachable block (ram,0x0262386c) */
/* WARNING: Removing unreachable block (ram,0x02623898) */
/* WARNING: Removing unreachable block (ram,0x026238b0) */
/* WARNING: Removing unreachable block (ram,0x026238e8) */
/* WARNING: Removing unreachable block (ram,0x026238f0) */
/* WARNING: Removing unreachable block (ram,0x026238f8) */
/* WARNING: Removing unreachable block (ram,0x02623950) */
/* WARNING: Removing unreachable block (ram,0x02623908) */
/* WARNING: Removing unreachable block (ram,0x02623910) */
/* WARNING: Removing unreachable block (ram,0x02623924) */
/* WARNING: Removing unreachable block (ram,0x02623954) */
/* WARNING: Removing unreachable block (ram,0x02623960) */
/* WARNING: Removing unreachable block (ram,0x0262399c) */
/* WARNING: Removing unreachable block (ram,0x026239a4) */
/* WARNING: Removing unreachable block (ram,0x0262392c) */
/* WARNING: Removing unreachable block (ram,0x02623850) */
/* WARNING: Removing unreachable block (ram,0x0241412c) */
/* WARNING: Removing unreachable block (ram,0x02414138) */
/* WARNING: Removing unreachable block (ram,0x02414134) */
/* WARNING: Removing unreachable block (ram,0x0262380c) */
/* WARNING: Removing unreachable block (ram,0x024139a0) */
/* WARNING: Removing unreachable block (ram,0x024139ac) */
/* WARNING: Removing unreachable block (ram,0x024139dc) */
/* WARNING: Removing unreachable block (ram,0x024139f4) */
/* WARNING: Removing unreachable block (ram,0x02413a24) */
/* WARNING: Removing unreachable block (ram,0x02413a58) */
/* WARNING: Removing unreachable block (ram,0x02413a70) */
/* WARNING: Removing unreachable block (ram,0x02413a74) */
/* WARNING: Removing unreachable block (ram,0x02413b34) */
/* WARNING: Removing unreachable block (ram,0x02413b44) */
/* WARNING: Removing unreachable block (ram,0x02413b4c) */
/* WARNING: Removing unreachable block (ram,0x02413b50) */
/* WARNING: Removing unreachable block (ram,0x02413b64) */
/* WARNING: Removing unreachable block (ram,0x02413b6c) */
/* WARNING: Removing unreachable block (ram,0x02413b90) */
/* WARNING: Removing unreachable block (ram,0x02413ba8) */
/* WARNING: Removing unreachable block (ram,0x02413a98) */
/* WARNING: Removing unreachable block (ram,0x02413a9c) */
/* WARNING: Removing unreachable block (ram,0x02413aa4) */
/* WARNING: Removing unreachable block (ram,0x02413aa8) */
/* WARNING: Removing unreachable block (ram,0x02413ab4) */
/* WARNING: Removing unreachable block (ram,0x02413ac0) */
/* WARNING: Removing unreachable block (ram,0x02413adc) */
/* WARNING: Removing unreachable block (ram,0x02413bd8) */
/* WARNING: Removing unreachable block (ram,0x02413bdc) */
/* WARNING: Removing unreachable block (ram,0x02413c0c) */
/* WARNING: Removing unreachable block (ram,0x02413c24) */
/* WARNING: Removing unreachable block (ram,0x02413af0) */
/* WARNING: Removing unreachable block (ram,0x02413b1c) */
/* WARNING: Removing unreachable block (ram,0x02413b08) */
/* WARNING: Removing unreachable block (ram,0x02413b18) */
/* WARNING: Removing unreachable block (ram,0x02413bb8) */
/* WARNING: Removing unreachable block (ram,0x024139a8) */
/* WARNING: Removing unreachable block (ram,0x011db768) */
/* WARNING: Removing unreachable block (ram,0x011db77c) */
/* WARNING: Removing unreachable block (ram,0x011db7a4) */
/* WARNING: Removing unreachable block (ram,0x011db7ac) */
/* WARNING: Removing unreachable block (ram,0x011db7b4) */
/* WARNING: Removing unreachable block (ram,0x011db804) */
/* WARNING: Removing unreachable block (ram,0x011db80c) */
/* WARNING: Removing unreachable block (ram,0x011db810) */
/* WARNING: Removing unreachable block (ram,0x011db824) */
/* WARNING: Removing unreachable block (ram,0x011db87c) */
/* WARNING: Removing unreachable block (ram,0x011db894) */
/* WARNING: Removing unreachable block (ram,0x011db89c) */
/* WARNING: Removing unreachable block (ram,0x011db8a0) */
/* WARNING: Removing unreachable block (ram,0x011db8d0) */
/* WARNING: Removing unreachable block (ram,0x011db944) */
/* WARNING: Removing unreachable block (ram,0x011dbb88) */
/* WARNING: Removing unreachable block (ram,0x011dbbb0) */
/* WARNING: Removing unreachable block (ram,0x011dbbd8) */
/* WARNING: Removing unreachable block (ram,0x011dbbe0) */
/* WARNING: Removing unreachable block (ram,0x011dbbe8) */
/* WARNING: Removing unreachable block (ram,0x011dbc30) */
/* WARNING: Removing unreachable block (ram,0x011dbc48) */
/* WARNING: Removing unreachable block (ram,0x011dbc74) */
/* WARNING: Removing unreachable block (ram,0x011dbc84) */
/* WARNING: Removing unreachable block (ram,0x011dbc8c) */
/* WARNING: Removing unreachable block (ram,0x011dbc90) */
/* WARNING: Removing unreachable block (ram,0x011dbcd8) */
/* WARNING: Removing unreachable block (ram,0x011dbcfc) */
/* WARNING: Removing unreachable block (ram,0x011dbd04) */
/* WARNING: Removing unreachable block (ram,0x011dbd0c) */
/* WARNING: Removing unreachable block (ram,0x011dbd18) */
/* WARNING: Removing unreachable block (ram,0x011dbd20) */
/* WARNING: Removing unreachable block (ram,0x011dbd48) */
/* WARNING: Removing unreachable block (ram,0x011dbd70) */
/* WARNING: Removing unreachable block (ram,0x011dbda0) */
/* WARNING: Removing unreachable block (ram,0x011dbdb8) */
/* WARNING: Removing unreachable block (ram,0x011dbdcc) */
/* WARNING: Removing unreachable block (ram,0x011dbdc4) */
/* WARNING: Removing unreachable block (ram,0x011dbdd0) */
/* WARNING: Removing unreachable block (ram,0x011dbdec) */
/* WARNING: Removing unreachable block (ram,0x011f24b0) */
/* WARNING: Removing unreachable block (ram,0x011f24c4) */
/* WARNING: Removing unreachable block (ram,0x011f24cc) */
/* WARNING: Removing unreachable block (ram,0x011f24d4) */
/* WARNING: Removing unreachable block (ram,0x011f24e0) */
/* WARNING: Removing unreachable block (ram,0x011f24f8) */
/* WARNING: Removing unreachable block (ram,0x011f2504) */
/* WARNING: Removing unreachable block (ram,0x011f251c) */
/* WARNING: Removing unreachable block (ram,0x011db57c) */
/* WARNING: Removing unreachable block (ram,0x011db5ac) */
/* WARNING: Removing unreachable block (ram,0x011db5c4) */
/* WARNING: Removing unreachable block (ram,0x011db5d0) */
/* WARNING: Removing unreachable block (ram,0x011db5e8) */
/* WARNING: Removing unreachable block (ram,0x011db608) */
/* WARNING: Removing unreachable block (ram,0x011db610) */
/* WARNING: Removing unreachable block (ram,0x011db61c) */
/* WARNING: Removing unreachable block (ram,0x011db628) */
/* WARNING: Removing unreachable block (ram,0x011db630) */
/* WARNING: Removing unreachable block (ram,0x011db648) */
/* WARNING: Removing unreachable block (ram,0x011db654) */
/* WARNING: Removing unreachable block (ram,0x011db680) */
/* WARNING: Removing unreachable block (ram,0x011db688) */
/* WARNING: Removing unreachable block (ram,0x011db68c) */
/* WARNING: Removing unreachable block (ram,0x011dbdf8) */
/* WARNING: Removing unreachable block (ram,0x011db6a0) */
/* WARNING: Removing unreachable block (ram,0x011db6d4) */
/* WARNING: Removing unreachable block (ram,0x011db6dc) */
/* WARNING: Removing unreachable block (ram,0x011db6e4) */
/* WARNING: Removing unreachable block (ram,0x011db6f0) */
/* WARNING: Removing unreachable block (ram,0x011db704) */
/* WARNING: Removing unreachable block (ram,0x011db714) */
/* WARNING: Removing unreachable block (ram,0x011db71c) */
/* WARNING: Removing unreachable block (ram,0x011db720) */
/* WARNING: Removing unreachable block (ram,0x011db954) */
/* WARNING: Removing unreachable block (ram,0x011db958) */
/* WARNING: Removing unreachable block (ram,0x011db974) */
/* WARNING: Removing unreachable block (ram,0x011db980) */
/* WARNING: Removing unreachable block (ram,0x011db730) */
/* WARNING: Removing unreachable block (ram,0x011db734) */
/* WARNING: Removing unreachable block (ram,0x011db750) */
/* WARNING: Removing unreachable block (ram,0x011dbe18) */
/* WARNING: Removing unreachable block (ram,0x011dbe40) */
/* WARNING: Removing unreachable block (ram,0x011dbe58) */
/* WARNING: Removing unreachable block (ram,0x011dbe5c) */
/* WARNING: Removing unreachable block (ram,0x011dbe78) */
/* WARNING: Removing unreachable block (ram,0x011dbea4) */
/* WARNING: Removing unreachable block (ram,0x011dbeac) */
/* WARNING: Removing unreachable block (ram,0x011dbeb4) */
/* WARNING: Removing unreachable block (ram,0x011dbec4) */
/* WARNING: Removing unreachable block (ram,0x011dbef8) */
/* WARNING: Removing unreachable block (ram,0x011dbf84) */
/* WARNING: Removing unreachable block (ram,0x011dbf9c) */
/* WARNING: Removing unreachable block (ram,0x011dbfac) */
/* WARNING: Removing unreachable block (ram,0x011dbfc4) */
/* WARNING: Removing unreachable block (ram,0x011dbffc) */
/* WARNING: Removing unreachable block (ram,0x011dc028) */
/* WARNING: Removing unreachable block (ram,0x011dc040) */
/* WARNING: Removing unreachable block (ram,0x011dc054) */
/* WARNING: Removing unreachable block (ram,0x011dc05c) */
/* WARNING: Removing unreachable block (ram,0x011dc064) */
/* WARNING: Removing unreachable block (ram,0x011dc070) */
/* WARNING: Removing unreachable block (ram,0x011dc094) */
/* WARNING: Removing unreachable block (ram,0x011dc09c) */
/* WARNING: Removing unreachable block (ram,0x011dc0a4) */
/* WARNING: Removing unreachable block (ram,0x011dc0d4) */
/* WARNING: Removing unreachable block (ram,0x011dc0bc) */
/* WARNING: Removing unreachable block (ram,0x011dbfdc) */
/* WARNING: Removing unreachable block (ram,0x011dbfec) */
/* WARNING: Removing unreachable block (ram,0x011dbf1c) */
/* WARNING: Removing unreachable block (ram,0x011db75c) */
/* WARNING: Removing unreachable block (ram,0x011f2198) */
/* WARNING: Removing unreachable block (ram,0x011f21a8) */
/* WARNING: Removing unreachable block (ram,0x011f21c0) */
/* WARNING: Removing unreachable block (ram,0x011f21cc) */
/* WARNING: Removing unreachable block (ram,0x011f4588) */
/* WARNING: Removing unreachable block (ram,0x011f4598) */
/* WARNING: Removing unreachable block (ram,0x011f4560) */
/* WARNING: Removing unreachable block (ram,0x011f4578) */
/* WARNING: Removing unreachable block (ram,0x011f4580) */
/* WARNING: Removing unreachable block (ram,0x011f4520) */
/* WARNING: Removing unreachable block (ram,0x011f4530) */
/* WARNING: Removing unreachable block (ram,0x011f4548) */
/* WARNING: Removing unreachable block (ram,0x011f4554) */
/* WARNING: Removing unreachable block (ram,0x011f44e0) */
/* WARNING: Removing unreachable block (ram,0x011f44f0) */
/* WARNING: Removing unreachable block (ram,0x011f4508) */
/* WARNING: Removing unreachable block (ram,0x011f4514) */
/* WARNING: Removing unreachable block (ram,0x011f4418) */
/* WARNING: Removing unreachable block (ram,0x011f441c) */
/* WARNING: Removing unreachable block (ram,0x011f442c) */
/* WARNING: Removing unreachable block (ram,0x011f4444) */
/* WARNING: Removing unreachable block (ram,0x011f445c) */
/* WARNING: Removing unreachable block (ram,0x011f4464) */
/* WARNING: Removing unreachable block (ram,0x011f446c) */
/* WARNING: Removing unreachable block (ram,0x011f4484) */
/* WARNING: Removing unreachable block (ram,0x011f4490) */
/* WARNING: Removing unreachable block (ram,0x011f44b8) */
/* WARNING: Removing unreachable block (ram,0x011f44c8) */
/* WARNING: Removing unreachable block (ram,0x011f44d4) */
/* WARNING: Removing unreachable block (ram,0x011f3f74) */
/* WARNING: Removing unreachable block (ram,0x011f3f84) */
/* WARNING: Removing unreachable block (ram,0x011f45c0) */
/* WARNING: Removing unreachable block (ram,0x011f45d0) */
/* WARNING: Removing unreachable block (ram,0x011f3f4c) */
/* WARNING: Removing unreachable block (ram,0x011f3f64) */
/* WARNING: Removing unreachable block (ram,0x011f3f6c) */
/* WARNING: Removing unreachable block (ram,0x011f3e8c) */
/* WARNING: Removing unreachable block (ram,0x011f3e9c) */
/* WARNING: Removing unreachable block (ram,0x011f3eac) */
/* WARNING: Removing unreachable block (ram,0x011f3ecc) */
/* WARNING: Removing unreachable block (ram,0x011f3ed4) */
/* WARNING: Removing unreachable block (ram,0x011f3ee0) */
/* WARNING: Removing unreachable block (ram,0x011f3ef4) */
/* WARNING: Removing unreachable block (ram,0x011f3f1c) */
/* WARNING: Removing unreachable block (ram,0x011f3f34) */
/* WARNING: Removing unreachable block (ram,0x011f3f40) */
/* WARNING: Removing unreachable block (ram,0x011f3dec) */
/* WARNING: Removing unreachable block (ram,0x011f3dfc) */
/* WARNING: Removing unreachable block (ram,0x011f3e0c) */
/* WARNING: Removing unreachable block (ram,0x011f3e34) */
/* WARNING: Removing unreachable block (ram,0x011f3e5c) */
/* WARNING: Removing unreachable block (ram,0x011f3e74) */
/* WARNING: Removing unreachable block (ram,0x011f3e80) */
/* WARNING: Removing unreachable block (ram,0x011f3d8c) */
/* WARNING: Removing unreachable block (ram,0x011f3d90) */
/* WARNING: Removing unreachable block (ram,0x011f3dac) */
/* WARNING: Removing unreachable block (ram,0x011f3dbc) */
/* WARNING: Removing unreachable block (ram,0x011f3dd4) */
/* WARNING: Removing unreachable block (ram,0x011f3de0) */
/* WARNING: Removing unreachable block (ram,0x011f3d30) */
/* WARNING: Removing unreachable block (ram,0x011f3d40) */
/* WARNING: Removing unreachable block (ram,0x011f3d50) */
/* WARNING: Removing unreachable block (ram,0x011f3b28) */
/* WARNING: Removing unreachable block (ram,0x011f3b38) */
/* WARNING: Removing unreachable block (ram,0x011f3a74) */
/* WARNING: Removing unreachable block (ram,0x011f3a84) */
/* WARNING: Removing unreachable block (ram,0x011f3a9c) */
/* WARNING: Removing unreachable block (ram,0x011f3ab4) */
/* WARNING: Removing unreachable block (ram,0x011f3abc) */
/* WARNING: Removing unreachable block (ram,0x011f3ac4) */
/* WARNING: Removing unreachable block (ram,0x011f3adc) */
/* WARNING: Removing unreachable block (ram,0x011f3ae8) */
/* WARNING: Removing unreachable block (ram,0x011f3b18) */
/* WARNING: Removing unreachable block (ram,0x011f3b20) */
/* WARNING: Removing unreachable block (ram,0x011f3a34) */
/* WARNING: Removing unreachable block (ram,0x011f3a44) */
/* WARNING: Removing unreachable block (ram,0x011f3a5c) */
/* WARNING: Removing unreachable block (ram,0x011f3a68) */
/* WARNING: Removing unreachable block (ram,0x011f39f0) */
/* WARNING: Removing unreachable block (ram,0x011f39f4) */
/* WARNING: Removing unreachable block (ram,0x011f3a04) */
/* WARNING: Removing unreachable block (ram,0x011f3a1c) */
/* WARNING: Removing unreachable block (ram,0x011f3a28) */
/* WARNING: Removing unreachable block (ram,0x011f40c0) */
/* WARNING: Removing unreachable block (ram,0x011f4080) */
/* WARNING: Removing unreachable block (ram,0x011f4090) */
/* WARNING: Removing unreachable block (ram,0x011f40a8) */
/* WARNING: Removing unreachable block (ram,0x011f40b4) */
/* WARNING: Removing unreachable block (ram,0x011f3ff0) */
/* WARNING: Removing unreachable block (ram,0x011f4000) */
/* WARNING: Removing unreachable block (ram,0x011f4018) */
/* WARNING: Removing unreachable block (ram,0x011f4030) */
/* WARNING: Removing unreachable block (ram,0x011f4038) */
/* WARNING: Removing unreachable block (ram,0x011f4040) */
/* WARNING: Removing unreachable block (ram,0x011f4058) */
/* WARNING: Removing unreachable block (ram,0x011f4388) */
/* WARNING: Removing unreachable block (ram,0x011f4398) */
/* WARNING: Removing unreachable block (ram,0x011f4288) */
/* WARNING: Removing unreachable block (ram,0x011f4298) */
/* WARNING: Removing unreachable block (ram,0x011f42a8) */
/* WARNING: Removing unreachable block (ram,0x011f4310) */
/* WARNING: Removing unreachable block (ram,0x011f4348) */
/* WARNING: Removing unreachable block (ram,0x011f4378) */
/* WARNING: Removing unreachable block (ram,0x011f4380) */
/* WARNING: Removing unreachable block (ram,0x011f41d0) */
/* WARNING: Removing unreachable block (ram,0x011f41e0) */
/* WARNING: Removing unreachable block (ram,0x011f41f0) */
/* WARNING: Removing unreachable block (ram,0x011f420c) */
/* WARNING: Removing unreachable block (ram,0x011f4218) */
/* WARNING: Removing unreachable block (ram,0x011f4230) */
/* WARNING: Removing unreachable block (ram,0x011f4258) */
/* WARNING: Removing unreachable block (ram,0x011f4270) */
/* WARNING: Removing unreachable block (ram,0x011f427c) */
/* WARNING: Removing unreachable block (ram,0x011f4190) */
/* WARNING: Removing unreachable block (ram,0x011f41a0) */
/* WARNING: Removing unreachable block (ram,0x011f41b8) */
/* WARNING: Removing unreachable block (ram,0x011f41c4) */
/* WARNING: Removing unreachable block (ram,0x011f4a8c) */
/* WARNING: Removing unreachable block (ram,0x011f4ac0) */
/* WARNING: Removing unreachable block (ram,0x011f4be4) */
/* WARNING: Removing unreachable block (ram,0x011f4c00) */
/* WARNING: Removing unreachable block (ram,0x011f4c0c) */
/* WARNING: Removing unreachable block (ram,0x011f4c3c) */
/* WARNING: Removing unreachable block (ram,0x011f38e8) */
/* WARNING: Removing unreachable block (ram,0x011f38f8) */
/* WARNING: Removing unreachable block (ram,0x011f43b4) */
/* WARNING: Removing unreachable block (ram,0x011f43cc) */
/* WARNING: Removing unreachable block (ram,0x011f45d8) */
/* WARNING: Removing unreachable block (ram,0x011f38c0) */
/* WARNING: Removing unreachable block (ram,0x011f38d8) */
/* WARNING: Removing unreachable block (ram,0x011f38e0) */
/* WARNING: Removing unreachable block (ram,0x011f3880) */
/* WARNING: Removing unreachable block (ram,0x011f3890) */
/* WARNING: Removing unreachable block (ram,0x011f38a8) */
/* WARNING: Removing unreachable block (ram,0x011f38b4) */
/* WARNING: Removing unreachable block (ram,0x011f3840) */
/* WARNING: Removing unreachable block (ram,0x011f3850) */
/* WARNING: Removing unreachable block (ram,0x011f3868) */
/* WARNING: Removing unreachable block (ram,0x011f3874) */
/* WARNING: Removing unreachable block (ram,0x011f3760) */
/* WARNING: Removing unreachable block (ram,0x011f3fac) */
/* WARNING: Removing unreachable block (ram,0x011f3fbc) */
/* WARNING: Removing unreachable block (ram,0x011f3fd4) */
/* WARNING: Removing unreachable block (ram,0x011f3fe0) */
/* WARNING: Removing unreachable block (ram,0x011f3768) */
/* WARNING: Removing unreachable block (ram,0x011f40c4) */
/* WARNING: Removing unreachable block (ram,0x011f40d4) */
/* WARNING: Removing unreachable block (ram,0x011f40ec) */
/* WARNING: Removing unreachable block (ram,0x011f4104) */
/* WARNING: Removing unreachable block (ram,0x011f410c) */
/* WARNING: Removing unreachable block (ram,0x011f4114) */
/* WARNING: Removing unreachable block (ram,0x011f412c) */
/* WARNING: Removing unreachable block (ram,0x011f4138) */
/* WARNING: Removing unreachable block (ram,0x011f4160) */
/* WARNING: Removing unreachable block (ram,0x011f4178) */
/* WARNING: Removing unreachable block (ram,0x011f4184) */
/* WARNING: Removing unreachable block (ram,0x011f3770) */
/* WARNING: Removing unreachable block (ram,0x011f45e0) */
/* WARNING: Removing unreachable block (ram,0x011f3774) */
/* WARNING: Removing unreachable block (ram,0x011f3784) */
/* WARNING: Removing unreachable block (ram,0x011f379c) */
/* WARNING: Removing unreachable block (ram,0x011f37b4) */
/* WARNING: Removing unreachable block (ram,0x011f37bc) */
/* WARNING: Removing unreachable block (ram,0x011f37c4) */
/* WARNING: Removing unreachable block (ram,0x011f37dc) */
/* WARNING: Removing unreachable block (ram,0x011f37e8) */
/* WARNING: Removing unreachable block (ram,0x011f3810) */
/* WARNING: Removing unreachable block (ram,0x011f3828) */
/* WARNING: Removing unreachable block (ram,0x011f3834) */
/* WARNING: Removing unreachable block (ram,0x02413984) */
/* WARNING: Removing unreachable block (ram,0x02413914) */
/* WARNING: Removing unreachable block (ram,0x02413930) */
/* WARNING: Removing unreachable block (ram,0x0241391c) */
/* WARNING: Removing unreachable block (ram,0x024129cc) */
/* WARNING: Removing unreachable block (ram,0x024129f0) */
/* WARNING: Removing unreachable block (ram,0x02412a08) */
/* WARNING: Removing unreachable block (ram,0x02412a3c) */
/* WARNING: Removing unreachable block (ram,0x02412a40) */
/* WARNING: Removing unreachable block (ram,0x02412a70) */
/* WARNING: Removing unreachable block (ram,0x02412a88) */
/* WARNING: Removing unreachable block (ram,0x02412ab4) */
/* WARNING: Removing unreachable block (ram,0x02412ac0) */
/* WARNING: Removing unreachable block (ram,0x02412b48) */
/* WARNING: Removing unreachable block (ram,0x02412b5c) */
/* WARNING: Removing unreachable block (ram,0x02412ad0) */
/* WARNING: Removing unreachable block (ram,0x02412ad8) */
/* WARNING: Removing unreachable block (ram,0x02412ae0) */
/* WARNING: Removing unreachable block (ram,0x02412aec) */
/* WARNING: Removing unreachable block (ram,0x02412b04) */
/* WARNING: Removing unreachable block (ram,0x02412b0c) */
/* WARNING: Removing unreachable block (ram,0x02412b18) */
/* WARNING: Removing unreachable block (ram,0x02412b20) */
/* WARNING: Removing unreachable block (ram,0x02412b24) */
/* WARNING: Removing unreachable block (ram,0x02412b38) */
/* WARNING: Removing unreachable block (ram,0x02412b44) */
/* WARNING: Removing unreachable block (ram,0x02412bb4) */
/* WARNING: Removing unreachable block (ram,0x02412a10) */
/* WARNING: Removing unreachable block (ram,0x011f3328) */
/* WARNING: Removing unreachable block (ram,0x011f3340) */
/* WARNING: Removing unreachable block (ram,0x011f3348) */
/* WARNING: Removing unreachable block (ram,0x011f3350) */
/* WARNING: Removing unreachable block (ram,0x011f335c) */
/* WARNING: Removing unreachable block (ram,0x011f3364) */
/* WARNING: Removing unreachable block (ram,0x011f336c) */
/* WARNING: Removing unreachable block (ram,0x011f3378) */
/* WARNING: Removing unreachable block (ram,0x011f33b4) */
/* WARNING: Removing unreachable block (ram,0x011f33b8) */
/* WARNING: Removing unreachable block (ram,0x024138fc) */
/* WARNING: Removing unreachable block (ram,0x02413934) */
/* WARNING: Removing unreachable block (ram,0x02413950) */
/* WARNING: Removing unreachable block (ram,0x02413968) */
/* WARNING: Removing unreachable block (ram,0x011f1f14) */
/* WARNING: Removing unreachable block (ram,0x011f1e78) */
/* WARNING: Removing unreachable block (ram,0x011f1e88) */
/* WARNING: Removing unreachable block (ram,0x011f1ea0) */
/* WARNING: Removing unreachable block (ram,0x011f1ea8) */
/* WARNING: Removing unreachable block (ram,0x011f1eb0) */
/* WARNING: Removing unreachable block (ram,0x011f1ebc) */
/* WARNING: Removing unreachable block (ram,0x011f1ec8) */
/* WARNING: Removing unreachable block (ram,0x011f1ed0) */
/* WARNING: Removing unreachable block (ram,0x011f1ed8) */
/* WARNING: Removing unreachable block (ram,0x011f1ee0) */
/* WARNING: Removing unreachable block (ram,0x011f1f18) */
/* WARNING: Removing unreachable block (ram,0x011f1f20) */
/* WARNING: Removing unreachable block (ram,0x011f1eec) */
/* WARNING: Removing unreachable block (ram,0x011f1ef4) */
/* WARNING: Removing unreachable block (ram,0x011f1efc) */
/* WARNING: Removing unreachable block (ram,0x011f1f08) */
/* WARNING: Removing unreachable block (ram,0x011f1e50) */
/* WARNING: Removing unreachable block (ram,0x011f1e5c) */
/* WARNING: Removing unreachable block (ram,0x011f1e64) */
/* WARNING: Removing unreachable block (ram,0x011f1e6c) */
/* WARNING: Removing unreachable block (ram,0x011f16f0) */
/* WARNING: Removing unreachable block (ram,0x011f1700) */
/* WARNING: Removing unreachable block (ram,0x011f1718) */
/* WARNING: Removing unreachable block (ram,0x011f1740) */
/* WARNING: Removing unreachable block (ram,0x011f1748) */
/* WARNING: Removing unreachable block (ram,0x011f1750) */
/* WARNING: Removing unreachable block (ram,0x011f1768) */
/* WARNING: Removing unreachable block (ram,0x011f1790) */
/* WARNING: Removing unreachable block (ram,0x011f17a8) */
/* WARNING: Removing unreachable block (ram,0x011f17d0) */
/* WARNING: Removing unreachable block (ram,0x011f1808) */
/* WARNING: Removing unreachable block (ram,0x011f1810) */
/* WARNING: Removing unreachable block (ram,0x011f1814) */
/* WARNING: Removing unreachable block (ram,0x011f1834) */
/* WARNING: Removing unreachable block (ram,0x011f184c) */
/* WARNING: Removing unreachable block (ram,0x011f1860) */
/* WARNING: Removing unreachable block (ram,0x011f1878) */
/* WARNING: Removing unreachable block (ram,0x011f1888) */
/* WARNING: Removing unreachable block (ram,0x011f1894) */
/* WARNING: Removing unreachable block (ram,0x011f18b0) */
/* WARNING: Removing unreachable block (ram,0x011f18c8) */
/* WARNING: Removing unreachable block (ram,0x011f18f0) */
/* WARNING: Removing unreachable block (ram,0x011f18f8) */
/* WARNING: Removing unreachable block (ram,0x011f1904) */
/* WARNING: Removing unreachable block (ram,0x011f1910) */
/* WARNING: Removing unreachable block (ram,0x011f1920) */
/* WARNING: Removing unreachable block (ram,0x011f1944) */
/* WARNING: Removing unreachable block (ram,0x011f195c) */
/* WARNING: Removing unreachable block (ram,0x011f1998) */
/* WARNING: Removing unreachable block (ram,0x011f19d4) */
/* WARNING: Removing unreachable block (ram,0x011f19ec) */
/* WARNING: Removing unreachable block (ram,0x011f19f8) */
/* WARNING: Removing unreachable block (ram,0x011f1a10) */
/* WARNING: Removing unreachable block (ram,0x011f1a30) */
/* WARNING: Removing unreachable block (ram,0x011f1a3c) */
/* WARNING: Removing unreachable block (ram,0x011f1a64) */
/* WARNING: Removing unreachable block (ram,0x011f1a74) */
/* WARNING: Removing unreachable block (ram,0x011f1a80) */
/* WARNING: Removing unreachable block (ram,0x011f1a98) */
/* WARNING: Removing unreachable block (ram,0x011f1ab8) */
/* WARNING: Removing unreachable block (ram,0x011f1ac0) */
/* WARNING: Removing unreachable block (ram,0x011f1ac8) */
/* WARNING: Removing unreachable block (ram,0x011f1ad4) */
/* WARNING: Removing unreachable block (ram,0x011f1ae4) */
/* WARNING: Removing unreachable block (ram,0x011f1b04) */
/* WARNING: Removing unreachable block (ram,0x011f1b14) */
/* WARNING: Removing unreachable block (ram,0x011f1b20) */
/* WARNING: Removing unreachable block (ram,0x011f1b38) */
/* WARNING: Removing unreachable block (ram,0x011f1b44) */
/* WARNING: Removing unreachable block (ram,0x011f1b6c) */
/* WARNING: Removing unreachable block (ram,0x011f1b7c) */
/* WARNING: Removing unreachable block (ram,0x011f1b88) */
/* WARNING: Removing unreachable block (ram,0x011f1b98) */
/* WARNING: Removing unreachable block (ram,0x011f1bb0) */
/* WARNING: Removing unreachable block (ram,0x011f1bc8) */
/* WARNING: Removing unreachable block (ram,0x011f1bd4) */
/* WARNING: Removing unreachable block (ram,0x011f1be4) */
/* WARNING: Removing unreachable block (ram,0x011f1bf0) */
/* WARNING: Removing unreachable block (ram,0x011f1c00) */
/* WARNING: Removing unreachable block (ram,0x011f1c24) */
/* WARNING: Removing unreachable block (ram,0x011f1c34) */
/* WARNING: Removing unreachable block (ram,0x011f1c40) */
/* WARNING: Removing unreachable block (ram,0x011f1c58) */
/* WARNING: Removing unreachable block (ram,0x011f1c74) */
/* WARNING: Removing unreachable block (ram,0x011f2b80) */
/* WARNING: Removing unreachable block (ram,0x011f2b84) */
/* WARNING: Removing unreachable block (ram,0x011f2b90) */
/* WARNING: Removing unreachable block (ram,0x011f2b98) */
/* WARNING: Removing unreachable block (ram,0x011f2ba0) */
/* WARNING: Removing unreachable block (ram,0x011f2bac) */
/* WARNING: Removing unreachable block (ram,0x011f2bbc) */
/* WARNING: Removing unreachable block (ram,0x011f2bc8) */
/* WARNING: Removing unreachable block (ram,0x011f2bd8) */
/* WARNING: Removing unreachable block (ram,0x011f2b08) */
/* WARNING: Removing unreachable block (ram,0x011f2b0c) */
/* WARNING: Removing unreachable block (ram,0x011f2b14) */
/* WARNING: Removing unreachable block (ram,0x011f2b20) */
/* WARNING: Removing unreachable block (ram,0x011f2b2c) */
/* WARNING: Removing unreachable block (ram,0x011f2b3c) */
/* WARNING: Removing unreachable block (ram,0x011f2b48) */
/* WARNING: Removing unreachable block (ram,0x011f2b58) */
/* WARNING: Removing unreachable block (ram,0x011f2b68) */
/* WARNING: Removing unreachable block (ram,0x011f2b74) */
/* WARNING: Removing unreachable block (ram,0x011f2bf0) */
/* WARNING: Removing unreachable block (ram,0x011f2bf4) */
/* WARNING: Removing unreachable block (ram,0x011f2bfc) */
/* WARNING: Removing unreachable block (ram,0x011f2c08) */
/* WARNING: Removing unreachable block (ram,0x011f2c14) */
/* WARNING: Removing unreachable block (ram,0x011f2c24) */
/* WARNING: Removing unreachable block (ram,0x011f2c30) */
/* WARNING: Removing unreachable block (ram,0x011f2c48) */
/* WARNING: Removing unreachable block (ram,0x011f2c54) */
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulong EngineQuick__GetOwnGoalScorer(long param_1,long *param_2,ulong param_3,uint param_4)

{
  uint uVar1;
  uint uVar2;
  byte bVar3;
  ushort uVar4;
  uint uVar5;
  undefined8 *******pppppppuVar6;
  bool bVar7;
  undefined2 uVar8;
  undefined4 uVar11;
  uint uVar12;
  int iVar13;
  undefined4 uVar14;
  long lVar17;
  undefined8 uVar18;
  ulong uVar19;
  long *plVar20;
  short sVar9;
  short sVar10;
  uint uVar15;
  int iVar16;
  ulong uVar21;
  undefined8 ******ppppppuVar22;
  undefined *puVar23;
  long lVar24;
  long lVar25;
  int extraout_w1;
  ulong extraout_x1;
  uint extraout_w1_00;
  undefined8 extraout_x1_00;
  undefined8 *puVar26;
  undefined8 *****pppppuVar27;
  long lVar28;
  uint *puVar29;
  long lVar30;
  undefined8 ****ppppuVar31;
  long *plVar32;
  undefined8 ******ppppppuVar33;
  ulong uVar34;
  undefined8 ******ppppppuVar35;
  undefined *unaff_x23;
  undefined8 uVar36;
  undefined *unaff_x24;
  undefined8 ******unaff_x25;
  byte bVar37;
  undefined8 *******unaff_x26;
  undefined *unaff_x27;
  undefined8 *******pppppppuVar38;
  undefined *puVar39;
  float fVar40;
  double extraout_d0;
  double extraout_d0_00;
  ulong unaff_d8;
  float fVar41;
  double dVar42;
  undefined8 *****unaff_d9;
  float fVar43;
  undefined1 auVar44 [16];
  undefined1 auVar45 [12];
  undefined8 in_stack_00000000;
  undefined8 uStack0000000000000008;
  long alStack_3a0 [2];
  uint uStack_384;
  undefined8 *******pppppppuStack_310;
  undefined *puStack_308;
  undefined1 auStack_300 [8];
  undefined8 uStack_2f8;
  undefined *puStack_2f0;
  undefined8 uStack_2e8;
  undefined8 *******pppppppuStack_2e0;
  undefined *puStack_2d8;
  undefined8 ******ppppppuStack_2d0;
  undefined *puStack_2c8;
  undefined8 ******ppppppuStack_2c0;
  ulong uStack_2b8;
  undefined8 *******pppppppuStack_2b0;
  undefined *puStack_2a8;
  undefined8 *******pppppppuStack_2a0;
  undefined *puStack_298;
  undefined8 *******pppppppuStack_290;
  undefined *puStack_288;
  undefined *puStack_280;
  undefined *puStack_278;
  undefined8 *******pppppppuStack_270;
  undefined *puStack_268;
  undefined8 *******pppppppuStack_260;
  undefined *puStack_258;
  undefined8 *******pppppppuStack_250;
  undefined *puStack_248;
  undefined8 ******ppppppuStack_240;
  undefined *puStack_238;
  long *plStack_230;
  ulong uStack_228;
  undefined8 *******pppppppuStack_220;
  undefined *puStack_218;
  undefined8 *******pppppppuStack_210;
  undefined *puStack_208;
  undefined8 ******ppppppuStack_200;
  undefined8 ******ppppppuStack_1f8;
  long *plStack_1f0;
  ulong uStack_1e8;
  undefined8 *******pppppppuStack_1e0;
  undefined *puStack_1d8;
  ulong uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 *******pppppppuStack_1b0;
  undefined8 ******ppppppuStack_1a8;
  undefined *puStack_1a0;
  undefined *puStack_198;
  undefined8 ******ppppppuStack_190;
  undefined8 ******ppppppuStack_188;
  long *plStack_180;
  ulong uStack_178;
  undefined8 *******pppppppuStack_170;
  undefined *puStack_168;
  long *plStack_160;
  ulong uStack_158;
  undefined8 *******pppppppuStack_150;
  undefined *puStack_148;
  undefined *puStack_140;
  undefined *puStack_138;
  undefined8 ******ppppppuStack_130;
  undefined8 ******ppppppuStack_128;
  long *plStack_120;
  ulong uStack_118;
  undefined8 *******pppppppuStack_110;
  undefined *puStack_108;
  undefined *apuStack_100 [2];
  undefined8 ******ppppppuStack_f0;
  undefined *puStack_e8;
  long *plStack_e0;
  undefined8 uStack_d8;
  undefined8 *******pppppppuStack_d0;
  undefined *puStack_c8;
  ulong auStack_c0 [2];
  undefined8 *******pppppppuStack_b0;
  undefined8 ******ppppppuStack_a8;
  undefined *puStack_a0;
  undefined *puStack_98;
  undefined8 ******ppppppuStack_90;
  long *plStack_88;
  long *plStack_80;
  long lStack_78;
  undefined8 ******ppppppuStack_70;
  undefined *puStack_68;
  uint uStack_54;
  undefined8 uStack_50;
  undefined8 uStack_48;
  int iStack_38;
  uint uStack_34;
  
  uStack0000000000000008 = in_stack_00000000;
  ppppppuVar35 = (undefined8 ******)0x3d70000;
  plVar32 = (long *)(param_3 & 0xffffffff);
  uStack_34 = param_4;
  if ((bRam0000000003d700da & 1) == 0) {
    func_0x010ec578(0x8620);
    bRam0000000003d700da = 1;
  }
  iStack_38 = 0;
  uStack_50 = 0;
  uStack_48 = 0;
  if ((param_1 != 0) && (lVar17 = func_0x02416858(param_1,0), lVar17 != 0)) {
    unaff_x24 = &DAT_03d92b48;
    lVar17 = func_0x02bfbc50(lVar17,_DAT_03d92b48,0);
    if (lVar17 != 0) {
      unaff_x23 = &DAT_03db0760;
      ppppppuVar35 = (undefined8 ******)func_0x01823c68(lVar17,_DAT_03db0760);
      uVar18 = func_0x020a4ea0(&uStack_34,0);
      uVar18 = func_0x02178d80(_DAT_03d8f1a0,uVar18,0);
      if (ppppppuVar35 != (undefined8 ******)0x0) {
        (*(code *)(*ppppppuVar35)[0xbc])(ppppppuVar35,uVar18,(*ppppppuVar35)[0xbd]);
        uVar19 = func_0x02174688(param_2,_DAT_03d91518,0);
        if ((uVar19 & 1) == 0) {
          uVar19 = func_0x02174688(param_2,_DAT_03dba5b8,0);
          if ((uVar19 & 1) == 0) {
            uVar19 = func_0x02174688(param_2,_DAT_03ddfbf0,0);
            if ((uVar19 & 1) == 0) {
              uVar19 = func_0x02174688(param_2,_DAT_03d9caa0,0);
              if ((uVar19 & 1) == 0) {
                uVar19 = func_0x02174688(param_2,_DAT_03d929d8,0);
                if ((uVar19 & 1) == 0) goto code_r0x011f12c4;
                if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                unaff_x25 = (undefined8 ******)&DAT_03dc56d8;
                param_2 = *(long **)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                  func_0x010ec624(_DAT_03dc56d8);
                }
                uVar11 = func_0x013e1e30(plVar32,0);
                if (param_2 != (long *)0x0) {
                  lVar17 = func_0x014df67c(param_2,uVar11,0,0);
                  if (lVar17 == 0) {
                    uVar11 = 0xffffffff;
                    ppppppuVar35 = (undefined8 ******)0xffffffff;
                  }
                  else {
                    lVar17 = *(long *)(lVar17 + 0x20);
                    if (lVar17 == 0) goto code_r0x011f1624;
                    ppppppuVar35 = (undefined8 ******)(ulong)*(uint *)(lVar17 + 0x38);
                    uVar11 = *(undefined4 *)(lVar17 + 0x40);
                  }
                  if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                    func_0x010ec624();
                  }
                  uVar14 = func_0x013e4d1c(plVar32,0);
                  uVar15 = func_0x013e8174(plVar32,uVar14,ppppppuVar35,uVar11,0);
                  uVar12 = uStack_34;
                  param_2 = (long *)(ulong)uStack_34;
                  plVar32 = (long *)(ulong)uVar15;
                  lVar17 = func_0x02416858(param_1,0);
                  if ((lVar17 != 0) &&
                     (lVar17 = func_0x02bfbc50(lVar17,_DAT_03e01d18,0), lVar17 != 0)) {
                    uVar15 = uVar15 - uVar12;
                    ppppppuVar35 = (undefined8 ******)(ulong)uVar15;
                    plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                    if ((int)uVar15 < 1) {
                      if (((*(ushort *)(_DAT_03df6370 + 0x12e) >> 9 & 1) != 0) &&
                         (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                        func_0x010ec624(_DAT_03df6370);
                      }
                      uVar18 = func_0x014c38d0(_DAT_03d86ab0,0);
                    }
                    else {
                      if (((*(ushort *)(_DAT_03df6370 + 0x12e) >> 9 & 1) != 0) &&
                         (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                        func_0x010ec624(_DAT_03df6370);
                      }
                      param_2 = (long *)func_0x014c38d0(_DAT_03dec9e8,0);
                      uStack_54 = uVar15;
                      uVar18 = func_0x010ec634(_DAT_03de08a8,&uStack_54);
                      uVar18 = func_0x02183ebc(param_2,_DAT_03dc9bc0,uVar18,0);
                    }
                    goto joined_r0x011f0fc4;
                  }
                }
              }
              else {
                ppppppuVar35 = (undefined8 ******)&DAT_03dc56d8;
                if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                uVar15 = func_0x013e61a4(plVar32,0);
                uVar15 = uStack_34 + (uVar15 & 0xff);
                if (9 < (int)uVar15) {
                  uVar15 = 10;
                }
                plVar32 = (long *)(ulong)uVar15;
                lVar17 = func_0x02416858(param_1,0);
                if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03da9108,0), lVar17 != 0)
                   ) {
                  unaff_x25 = (undefined8 ******)&DAT_03dcf558;
                  param_2 = (long *)func_0x01823c68(lVar17,_DAT_03dcf558);
                  if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
                    func_0x010ec624(_DAT_03e04358);
                  }
                  lVar17 = func_0x0133b538(0);
                  if ((lVar17 != 0) &&
                     (uVar18 = func_0x013472f8(lVar17,plVar32,0), param_2 != (long *)0x0)) {
                    func_0x02192eac(param_2,uVar18,0);
                    lVar17 = func_0x02416858(param_1,0);
                    if (lVar17 != 0) {
                      unaff_x26 = (undefined8 *******)&DAT_03db4e50;
                      lVar17 = func_0x02bfbc50(lVar17,_DAT_03db4e50,0);
                      if ((lVar17 != 0) &&
                         (lVar17 = func_0x01823c68(lVar17,_DAT_03dcf558), lVar17 != 0)) {
                        func_0x02193628((float)(int)uVar15 / 10.0,lVar17,0);
                        lVar17 = func_0x02416858(param_1,0);
                        if ((lVar17 != 0) &&
                           (lVar17 = func_0x02bfbc50(lVar17,_DAT_03db4e50,0), lVar17 != 0)) {
                          param_2 = (long *)func_0x01823c68(lVar17,_DAT_03dcf558);
                          lVar17 = func_0x02416858(param_1,0);
                          if ((((lVar17 != 0) &&
                               (lVar17 = func_0x02bfbc50(lVar17,_DAT_03db4e50,0), lVar17 != 0)) &&
                              (lVar17 = func_0x01823c68(lVar17,_DAT_03dcf558), lVar17 != 0)) &&
                             (func_0x012e8f9c(*(undefined4 *)(lVar17 + 0xdc),0),
                             param_2 != (long *)0x0)) {
                            (**(code **)(*param_2 + 0x2a0))
                                      (param_2,*(undefined8 *)(*param_2 + 0x2a8));
                            lVar17 = func_0x02416858(param_1,0);
                            if ((lVar17 != 0) &&
                               (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dadd60,0), lVar17 != 0)) {
                              plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                              if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                                 (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                                func_0x010ec624(_DAT_03dc56d8);
                              }
                              uVar18 = func_0x013ece64(uVar15,0);
                              param_2 = plVar20;
                              if (plVar20 != (long *)0x0) {
                                lVar17 = *plVar20;
                                goto code_r0x011f12b8;
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            else {
              lVar17 = func_0x02416858(param_1,0);
              if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dad918,0), lVar17 != 0))
              {
                param_2 = (long *)func_0x01823c68(lVar17,_DAT_03de5d00);
                if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                  func_0x010ec624(_DAT_03dc56d8);
                }
                uVar15 = func_0x013e5054(plVar32,0);
                iStack_38 = uStack_34 * 10 + (uVar15 & 0xff);
                if (99 < iStack_38) {
                  iStack_38 = 100;
                }
                if (((param_2 != (long *)0x0) && (lVar17 = func_0x0240d68c(param_2,0), lVar17 != 0))
                   && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03da2008,0), lVar17 != 0)) {
                  plVar32 = (long *)func_0x01823c68(lVar17,_DAT_03dcf558);
                  ppppppuVar35 = (undefined8 ******)&DAT_03dc0ee8;
                  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
                    func_0x010ec624(_DAT_03dc0ee8);
                  }
                  lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                  if ((lVar17 != 0) &&
                     (func_0x014e0eb0((float)iStack_38,lVar17,0), plVar32 != (long *)0x0)) {
                    (**(code **)(*plVar32 + 0x2a0))(plVar32,*(undefined8 *)(*plVar32 + 0x2a8));
                    *(float *)((long)param_2 + 0x44) = (float)iStack_38;
                    lVar17 = func_0x02416858(param_1,0);
                    if ((lVar17 != 0) &&
                       (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dadd60,0), lVar17 != 0)) {
                      plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                      uVar18 = func_0x020a4ea0(&iStack_38,0);
                      uVar18 = func_0x02178d80(uVar18,_DAT_03dd5cf0,0);
                      goto joined_r0x011f0fc4;
                    }
                  }
                }
              }
            }
          }
          else {
code_r0x011f12c4:
            uVar15 = uStack_34;
            if (**(long **)(_DAT_03da5f30 + 0xb8) != 0) {
              plVar32 = (long *)(ulong)uStack_34;
              iVar13 = func_0x013b2e54(**(long **)(_DAT_03da5f30 + 0xb8),0);
              if (iVar13 < (int)uVar15) {
                lVar17 = func_0x02416858(param_1,0);
                if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03d92b48,0), lVar17 != 0)
                   ) {
                  plVar32 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                  func_0x0240cc94(0);
                  if (plVar32 != (long *)0x0) {
                    (**(code **)(*plVar32 + 0x2a0))(plVar32,*(undefined8 *)(*plVar32 + 0x2a8));
                    lVar17 = func_0x02416858(param_1,0);
                    if (((lVar17 != 0) &&
                        (lVar17 = func_0x02bfbc50(lVar17,_DAT_03de0770,0), lVar17 != 0)) &&
                       (lVar17 = func_0x01823c68(lVar17,_DAT_03da07d0), lVar17 != 0)) {
                      uVar18 = 0;
                      goto code_r0x011f1420;
                    }
                  }
                }
              }
              else {
                uStack_50 = 0;
                uStack_48 = 0;
                func_0x0240d510(_DAT_03dde020,&uStack_50,0);
                lVar17 = func_0x02416858(param_1,0);
                if (((lVar17 != 0) &&
                    (lVar17 = func_0x02bfbc50(lVar17,_DAT_03d92b48,0), lVar17 != 0)) &&
                   (plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760), plVar20 != (long *)0x0)
                   ) {
                  (**(code **)(*plVar20 + 0x2a0))
                            (uStack_50 & 0xffffffff,uStack_50._4_4_,(undefined4)uStack_48,
                             uStack_48._4_4_,plVar20,*(undefined8 *)(*plVar20 + 0x2a8));
                  lVar17 = func_0x02416858(param_1,0);
                  if (((lVar17 != 0) &&
                      (lVar17 = func_0x02bfbc50(lVar17,_DAT_03de0770,0), lVar17 != 0)) &&
                     (lVar17 = func_0x01823c68(lVar17,_DAT_03da07d0), lVar17 != 0)) {
                    uVar18 = 1;
code_r0x011f1420:
                    uVar19 = func_0x02271548(lVar17,uVar18,0);
                    return uVar19;
                  }
                }
              }
            }
          }
        }
        else {
          if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          lVar17 = func_0x013e9740(plVar32,0);
          if (lVar17 != 0) {
            fVar43 = *(float *)(lVar17 + 0x18);
            lVar17 = func_0x013e9740(plVar32,0);
            if (lVar17 != 0) {
              fVar41 = *(float *)(lVar17 + 0x14);
              unaff_d9 = (undefined8 *****)(ulong)(uint)fVar41;
              if (((*(byte *)(_DAT_03d90f58 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03d90f58 + 0xe0) == 0)) {
                func_0x010ec624();
              }
              unaff_d8 = 0;
              fVar40 = (float)*(int *)(*(long *)(_DAT_03d90f58 + 0xb8) + 8);
              if (fVar43 < fVar40) {
                if (((*(byte *)(_DAT_03d90f58 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03d90f58 + 0xe0) == 0)) {
                  func_0x010ec624();
                  fVar40 = (float)*(int *)(*(long *)(_DAT_03d90f58 + 0xb8) + 8);
                }
                unaff_d8 = (ulong)(uint)((fVar40 - fVar43) + 0.0);
              }
              if (((*(byte *)(_DAT_03d90f58 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03d90f58 + 0xe0) == 0)) {
                func_0x010ec624();
              }
              fVar43 = (float)*(int *)(*(long *)(_DAT_03d90f58 + 0xb8) + 4);
              if (fVar41 < fVar43) {
                if (((*(byte *)(_DAT_03d90f58 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03d90f58 + 0xe0) == 0)) {
                  func_0x010ec624();
                  fVar43 = (float)*(int *)(*(long *)(_DAT_03d90f58 + 0xb8) + 4);
                }
                unaff_d8 = (ulong)(uint)((float)unaff_d8 + (fVar43 - fVar41));
              }
              uVar15 = uStack_34;
              fVar43 = (float)unaff_d8;
              if (10.0 <= fVar43) {
                plVar32 = (long *)(ulong)uStack_34;
                lVar17 = func_0x02416858(param_1,0);
                if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dd6b00,0), lVar17 != 0)
                   ) {
                  unaff_d9 = (undefined8 *****)(ulong)(uint)(float)(int)(uVar15 * 10);
                  plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                  if (fVar43 < (float)(int)(uVar15 * 10)) {
                    if ((*(byte *)(_DAT_03de5068 + 0x12f) >> 1 & 1) != 0) {
                      iVar13 = *(int *)(_DAT_03de5068 + 0xe0);
                      goto joined_r0x011f1030;
                    }
                    goto code_r0x011f1038;
                  }
                  uStack_54 = uStack_34 * 10;
                  goto code_r0x011f1280;
                }
              }
              else {
                lVar17 = func_0x02416858(param_1,0);
                plVar32 = (long *)&DAT_03d90f58;
                if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dd6b00,0), lVar17 != 0)
                   ) {
                  plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
                  if ((*(byte *)(_DAT_03de5068 + 0x12f) >> 1 & 1) != 0) {
                    iVar13 = *(int *)(_DAT_03de5068 + 0xe0);
joined_r0x011f1030:
                    if (iVar13 == 0) {
                      func_0x010ec624(_DAT_03de5068);
                    }
                  }
code_r0x011f1038:
                  uStack_54 = (uint)fVar43;
code_r0x011f1280:
                  uVar18 = func_0x010ec634(_DAT_03de08a8,&uStack_54);
                  uVar18 = func_0x02183df8(_DAT_03db2260,uVar18,0);
joined_r0x011f0fc4:
                  plVar32 = plVar20;
                  if (plVar20 != (long *)0x0) {
                    lVar17 = *plVar20;
code_r0x011f12b8:
                    (**(code **)(lVar17 + 0x5e0))(plVar20,uVar18,*(undefined8 *)(lVar17 + 0x5e8));
                    goto code_r0x011f12c4;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
code_r0x011f1624:
  func_0x010ec648();
  puStack_68 = &UNK_011f1628;
  auStack_c0[0] = unaff_d8;
  pppppppuStack_b0 = unaff_x26;
  ppppppuStack_a8 = unaff_x25;
  puStack_a0 = unaff_x24;
  puStack_98 = unaff_x23;
  ppppppuStack_90 = ppppppuVar35;
  plStack_88 = param_2;
  plStack_80 = plVar32;
  lStack_78 = param_1;
  ppppppuStack_70 = (undefined8 ******)(alStack_3a0 + 0x78);
  if ((bRam0000000003d700dd & 1) == 0) {
    func_0x010ec578(0x860d);
    bRam0000000003d700dd = 1;
  }
  if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
  if (lVar17 != 0) {
    ppppppuVar35 = (undefined8 ******)&DAT_03dd1c10;
    lVar17 = func_0x0274ece0(lVar17,0,_DAT_03dd1c10);
    if (((lVar17 != 0) && (lVar17 = func_0x02416858(lVar17,0), lVar17 != 0)) &&
       ((lVar17 = func_0x02bfbc50(lVar17,_DAT_03dd5538,0), lVar17 != 0 &&
        (uVar19 = func_0x0240d6cc(lVar17,0), uVar19 != 0)))) {
      plVar20 = (long *)0x1;
      pppppppuVar6 = (undefined8 *******)auStack_c0;
      uVar21 = uVar19;
      ppppppuVar33 = (undefined8 ******)&DAT_03de49f0;
      pppppppuVar38 = &ppppppuStack_70;
      puVar39 = &UNK_011f16f0;
      goto code_r0x02416928;
    }
  }
  auVar44 = func_0x010ec648();
  uVar19 = auVar44._0_8_;
  puStack_e8 = &DAT_03de49f0;
  uStack_d8 = 0x3d70000;
  puStack_c8 = &UNK_011f1cac;
  ppppppuVar33 = (undefined8 ******)0x3d70000;
  plVar20 = (long *)(auVar44._8_8_ & 0xffffffff);
  apuStack_100[0] = unaff_x23;
  ppppppuStack_f0 = ppppppuVar35;
  plStack_e0 = plVar32;
  pppppppuStack_d0 = &ppppppuStack_70;
  if ((bRam0000000003d700de & 1) == 0) {
    func_0x010ec578(0x862c);
    bRam0000000003d700de = 1;
  }
  if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar21 = func_0x013e9394(plVar20,0);
  if ((uVar21 & 1) == 0) {
code_r0x011f1d6c:
    ppppppuVar35 = (undefined8 ******)&DAT_03de49f0;
    if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    uVar21 = _DAT_03de49f0;
    *(int *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24) = auVar44._8_4_;
    uVar11 = *(undefined4 *)(*(long *)(uVar21 + 0xb8) + 0x24);
    if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc56d8 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03dc56d8);
    }
    uVar8 = func_0x013e1e30(uVar11,0);
    *(undefined2 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x28) = uVar8;
    ppppppuVar33 = (undefined8 ******)&DAT_03dc0ee8;
    if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
    if (lVar17 == 0) goto code_r0x011f1f44;
    uVar15 = func_0x014d55f8(lVar17,0);
    ppppppuVar33 = (undefined8 ******)(ulong)uVar15;
    if ((uint)*(ushort *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x28) == (uVar15 & 0xffff)) {
      if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      func_0x013e6f3c(auVar44._8_8_ & 0xffffffff,0);
    }
    puVar39 = &UNK_011f1e50;
    uVar21 = uVar19;
  }
  else {
    if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03df6370 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    uVar18 = func_0x014c38d0(_DAT_03dbdf30,0);
    func_0x012d7f4c(uVar18,0);
    lVar17 = func_0x0124d9f8(0);
    if (lVar17 != 0) {
      func_0x0124dfc8(lVar17,0);
      goto code_r0x011f1d6c;
    }
code_r0x011f1f44:
    puVar39 = &UNK_011f1f48;
    uVar21 = func_0x010ec648();
  }
  pppppppuVar6 = (undefined8 *******)&puStack_140;
  puStack_138 = &DAT_03dc56d8;
  pppppppuVar38 = &pppppppuStack_110;
  plVar32 = (long *)0x3d70000;
  puStack_140 = unaff_x24;
  ppppppuStack_130 = ppppppuVar35;
  ppppppuStack_128 = ppppppuVar33;
  plStack_120 = plVar20;
  uStack_118 = uVar19;
  pppppppuStack_110 = &pppppppuStack_d0;
  puStack_108 = puVar39;
  if ((bRam0000000003d700e0 & 1) == 0) {
    func_0x010ec578(0x8600);
    bRam0000000003d700e0 = 1;
  }
  lVar17 = func_0x0240d68c(uVar21,0);
  if ((((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03df7888,0), lVar17 != 0)) &&
      (uVar19 = func_0x0240d6cc(lVar17,0), uVar19 != 0)) &&
     ((lVar17 = func_0x02416858(uVar19,0), uVar21 = uVar19, lVar17 != 0 &&
      (lVar17 = func_0x02bfbc50(lVar17,_DAT_03de3d80,0), lVar17 != 0)))) {
    ppppppuVar35 = (undefined8 ******)&DAT_03db0760;
    plVar32 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
    ppppppuVar33 = (undefined8 ******)&DAT_03df6370;
    if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03df6370 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03df6370);
    }
    lVar17 = func_0x014c38d0(_DAT_03dbc600,0);
    if ((lVar17 != 0) && (uVar18 = func_0x02183048(lVar17,0), plVar32 != (long *)0x0)) {
      (**(code **)(*plVar32 + 0x5e0))(plVar32,uVar18,*(undefined8 *)(*plVar32 + 0x5e8));
      unaff_x24 = &DAT_03de49f0;
      if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar11 = *(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24);
      if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03dc56d8);
      }
      uVar34 = func_0x013e9590(uVar11,0);
      if ((uVar34 & 1) == 0) {
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar11 = *(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24);
        if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc56d8);
        }
        uVar34 = func_0x013e95fc(uVar11,0);
        if ((uVar34 & 1) != 0) {
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          puVar26 = (undefined8 *)&DAT_03dfe880;
          goto code_r0x011f2148;
        }
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        if (*(char *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x21) != '\0') {
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          uVar21 = func_0x014c38d0(_DAT_03dcef40,0);
          auVar44._8_8_ = uVar19;
          auVar44._0_8_ = uVar21;
          if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03de49f0);
          }
          ppppppuVar33 = (undefined8 ******)(ulong)*(uint *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24)
          ;
          if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          uVar18 = func_0x013e3f0c(ppppppuVar33,0);
          lVar25 = func_0x0158041c(uVar18,0);
          puVar39 = &UNK_011f22b8;
          lVar17 = _DAT_03dc9bc0;
          goto code_r0x0217841c;
        }
        if (cRam0000000003d6ff31 == '\0') {
          func_0x010ec578(0xac0d);
          cRam0000000003d6ff31 = '\x01';
        }
        lVar17 = **(long **)(_DAT_03dc1a00 + 0xb8);
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        plVar32 = (long *)0x0;
        if (lVar17 == 0) goto code_r0x011f23cc;
        lVar17 = func_0x014c13f4(lVar17,*(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),0);
        if (lVar17 != 0) {
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          puVar26 = (undefined8 *)&DAT_03dbb0e0;
          goto code_r0x011f2148;
        }
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar11 = *(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24);
        if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc56d8);
        }
        sVar9 = func_0x013e1e30(uVar11,0);
        plVar32 = (long *)0x0;
        if (sVar9 == 0) {
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          puVar26 = (undefined8 *)&DAT_03d91718;
          goto code_r0x011f2148;
        }
      }
      else {
        if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        puVar26 = (undefined8 *)&DAT_03df2408;
code_r0x011f2148:
        plVar32 = (long *)func_0x014c38d0(*puVar26,0);
      }
      uVar21 = func_0x0217f854(plVar32,0);
      if ((uVar21 & 1) == 0) {
        plVar20 = (long *)0x1;
        puVar39 = &UNK_011f2198;
        pppppppuVar6 = (undefined8 *******)&puStack_140;
        uVar21 = uVar19;
      }
      else {
        plVar20 = (long *)0x0;
        pppppppuVar6 = (undefined8 *******)apuStack_100;
        uVar21 = uStack_118;
        plVar32 = plStack_120;
        ppppppuVar33 = ppppppuStack_128;
        pppppppuVar38 = pppppppuStack_110;
        puVar39 = puStack_108;
      }
code_r0x02416928:
      *(undefined8 *******)((long)pppppppuVar6 + -0x30) = ppppppuVar33;
      *(long **)((long)pppppppuVar6 + -0x20) = plVar32;
      *(ulong *)((long)pppppppuVar6 + -0x18) = uVar21;
      *(undefined8 ********)((long)pppppppuVar6 + -0x10) = pppppppuVar38;
      *(undefined **)((long)pppppppuVar6 + -8) = puVar39;
      if (pcRam0000000003d7ae30 == (code *)0x0) {
        pcRam0000000003d7ae30 = (code *)func_0x010ec52c(&UNK_02fa8442);
      }
                    /* WARNING: Could not recover jumptable at 0x02416974. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      uVar19 = (*pcRam0000000003d7ae30)(uVar19,plVar20);
      return uVar19;
    }
  }
code_r0x011f23cc:
  puVar39 = &DAT_03dc56d8;
  uVar19 = func_0x010ec648();
  puStack_148 = &UNK_011f23d0;
  uVar19 = uVar19 & 0xffffffff;
  plStack_160 = plVar32;
  uStack_158 = uVar21;
  pppppppuStack_150 = pppppppuVar38;
  if ((bRam0000000003d700e3 & 1) == 0) {
    func_0x010ec578(0x85f8);
    bRam0000000003d700e3 = 1;
  }
  func_0x012e6100(0);
  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
  if (lVar17 == 0) {
    auVar44 = func_0x010ec648();
    uVar34 = auVar44._8_8_;
    uVar21 = auVar44._0_8_;
    pppppppuVar6 = (undefined8 *******)&uStack_1d0;
    puStack_198 = &DAT_03dc56d8;
    plStack_180 = (long *)&DAT_03dc0ee8;
    puStack_168 = &UNK_011f252c;
    pppppppuVar38 = &pppppppuStack_170;
    plVar32 = (long *)(uVar34 & 0xffffffff);
    pppppppuStack_1b0 = unaff_x26;
    ppppppuStack_1a8 = unaff_x25;
    puStack_1a0 = unaff_x24;
    ppppppuStack_190 = ppppppuVar35;
    ppppppuStack_188 = ppppppuVar33;
    uStack_178 = uVar19;
    pppppppuStack_170 = &pppppppuStack_150;
    if ((bRam0000000003d70118 & 1) == 0) {
      func_0x010ec578(0x862f);
      bRam0000000003d70118 = 1;
    }
    uVar18 = _DAT_03de3328;
    if (((*(byte *)(_DAT_03da6580 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03da6580 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    ppppppuVar33 = (undefined8 ******)func_0x0294ada0(uVar18,0);
    if (((*(byte *)(_DAT_03dbb130 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dbb130 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03dbb130);
    }
    lVar17 = func_0x02222380(ppppppuVar33,0);
    if (lVar17 == 0) goto code_r0x011f2da4;
    ppppppuVar33 = (undefined8 ******)func_0x020f5c94(lVar17,0);
    if (ppppppuVar33 == (undefined8 ******)0x0) goto code_r0x011f2ddc;
    uStack_1c8 = (undefined8 ******)((ulong)uStack_1c8 & 0xffffffff);
    unaff_x25 = (undefined8 ******)&DAT_03dba668;
    unaff_x26 = (undefined8 *******)&DAT_03dfa5c8;
    unaff_x27 = &DAT_03de49f0;
    unaff_x24 = &DAT_03dc8e48;
    do {
      pppppuVar27 = *ppppppuVar33;
      if ((ulong)*(ushort *)((long)pppppuVar27 + 0x126) != 0) {
        uVar19 = 0;
        ppppuVar31 = pppppuVar27[0x16] + 1;
        do {
          if (ppppuVar31[-1] == _DAT_03dba668) {
            pppppuVar27 = pppppuVar27 + (ulong)*(uint *)ppppuVar31 * 2 + 0x26;
            goto code_r0x011f2678;
          }
          uVar19 = uVar19 + 1;
          ppppuVar31 = ppppuVar31 + 2;
        } while (uVar19 < *(ushort *)((long)pppppuVar27 + 0x126));
      }
      pppppuVar27 = (undefined8 *****)func_0x0109c4b4(ppppppuVar33,_DAT_03dba668,0);
code_r0x011f2678:
      uVar19 = (*(code *)*pppppuVar27)(ppppppuVar33,pppppuVar27[1]);
      if ((uVar19 & 1) == 0) {
        ppppppuVar35 = (undefined8 ******)0x0;
        goto code_r0x011f28d8;
      }
      pppppuVar27 = *ppppppuVar33;
      if ((ulong)*(ushort *)((long)pppppuVar27 + 0x126) != 0) {
        uVar19 = 0;
        ppppuVar31 = pppppuVar27[0x16] + 1;
        do {
          if (ppppuVar31[-1] == _DAT_03dba668) {
            pppppuVar27 = pppppuVar27 + (ulong)(*(int *)ppppuVar31 + 1) * 2 + 0x26;
            goto code_r0x011f26e0;
          }
          uVar19 = uVar19 + 1;
          ppppuVar31 = ppppuVar31 + 2;
        } while (uVar19 < *(ushort *)((long)pppppuVar27 + 0x126));
      }
      pppppuVar27 = (undefined8 *****)func_0x0109c4b4(ppppppuVar33,_DAT_03dba668,1);
code_r0x011f26e0:
      plVar20 = (long *)(*(code *)*pppppuVar27)(ppppppuVar33,pppppuVar27[1]);
      if (plVar20 == (long *)0x0) goto code_r0x011f2dac;
      if (*(long *)(*plVar20 + 0x40) != *(long *)(_DAT_03dfa5c8 + 0x40)) goto code_r0x011f2da8;
      puVar29 = (uint *)func_0x010ec638();
      uVar15 = *puVar29;
      ppppppuVar35 = (undefined8 ******)(ulong)uVar15;
      uVar12 = auVar44._8_4_;
      if (uVar15 == uVar12) {
        *(uint *)(uVar21 + 0xc0) = uVar12;
        if (uVar12 == 2) {
          uStack_1c8 = (undefined8 ******)
                       CONCAT44(uStack_1c8._4_4_ | *(long *)(uVar21 + 0xb0) != 0,
                                (undefined4)uStack_1c8);
        }
        else if ((uVar12 != 3) && (*(long *)(uVar21 + 0xb0) != 0)) {
          if (*(long *)(uVar21 + 0xa0) == 0) goto code_r0x011f2dd0;
          ppppppuVar35 = (undefined8 ******)func_0x01824308(*(long *)(uVar21 + 0xa0),_DAT_03d88dc8);
          if (*(long *)(uVar21 + 0xb0) == 0) goto code_r0x011f2dc8;
          uVar18 = func_0x0274ece0(*(long *)(uVar21 + 0xb0),uVar34 & 0xffffffff,_DAT_03dd1c10);
          if (ppppppuVar35 == (undefined8 ******)0x0) goto code_r0x011f2dcc;
          func_0x0135d100(ppppppuVar35,uVar18,0);
        }
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
        if (lVar17 == 0) goto code_r0x011f2dc0;
        uVar19 = func_0x0274ece0(lVar17,uVar34 & 0xffffffff,_DAT_03dd1c10);
        if (uVar19 == 0) goto code_r0x011f2dc4;
        plVar20 = (long *)0x1;
        puVar39 = &UNK_011f28d0;
        pppppppuVar6 = (undefined8 *******)&uStack_1d0;
        goto code_r0x02416928;
      }
      if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
      if (lVar17 == 0) goto code_r0x011f2db0;
      uVar19 = func_0x0274f050(lVar17,uVar15,_DAT_03dc8e48);
      if ((uVar19 & 1) != 0) {
        if (((uVar15 == 2) || (*(long *)(uVar21 + 0xb0) == 0)) ||
           (uVar19 = func_0x0274f050(*(long *)(uVar21 + 0xb0),uVar15,_DAT_03dc8e48),
           (uVar19 & 1) == 0)) goto code_r0x011f27cc;
        if ((uStack_1c8._4_4_ & uVar15 == 3) == 0) goto code_r0x011f2784;
      }
    } while( true );
  }
  uVar18 = *(undefined8 *)(lVar17 + 0x4b0);
  if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar36 = func_0x013e9948(uVar19,0);
  uVar21 = func_0x012ed030(uVar18,uVar36,0);
  auVar44._8_8_ = uVar19;
  auVar44._0_8_ = uVar21;
  uVar18 = func_0x013e9948(uVar19,0);
  lVar25 = func_0x012e61c4(uVar18,0);
  pppppppuVar6 = (undefined8 *******)&plStack_160;
  lVar17 = _DAT_03d8f9d0;
  pppppppuVar38 = &pppppppuStack_150;
  puVar39 = &UNK_011f24b0;
code_r0x0217841c:
  do {
    *(undefined8 *******)((long)pppppppuVar6 + -0x30) = ppppppuVar35;
    *(undefined8 *******)((long)pppppppuVar6 + -0x28) = ppppppuVar33;
    *(undefined1 (*) [16])((long)pppppppuVar6 + -0x20) = auVar44;
    *(undefined8 ********)((long)pppppppuVar6 + -0x10) = pppppppuVar38;
    *(undefined **)((long)pppppppuVar6 + -8) = puVar39;
    ppppppuVar35 = (undefined8 ******)0x3d78000;
    if ((bRam0000000003d78500 & 1) == 0) {
      func_0x010ec578(0xa10e);
      bRam0000000003d78500 = 1;
    }
    if ((uVar21 == 0) && (uVar21 = **(ulong **)(_DAT_03dcfed0 + 0xb8), lVar17 == 0 && lVar25 == 0))
    {
      return uVar21;
    }
    if (lVar17 == 0) {
      lVar17 = **(long **)(_DAT_03dcfed0 + 0xb8);
    }
    lVar28 = lVar25;
    if (lVar25 == 0) {
      lVar28 = **(long **)(_DAT_03dcfed0 + 0xb8);
    }
    if (((uVar21 != 0) && (lVar17 != 0)) && (lVar28 != 0)) {
      uVar19 = func_0x010907b8(*(int *)(lVar17 + 0x10) + *(int *)(uVar21 + 0x10) +
                               *(int *)(lVar28 + 0x10));
      func_0x02180d10(uVar19,0,uVar21);
      func_0x02180d10(uVar19,*(undefined4 *)(uVar21 + 0x10),lVar17);
      func_0x02180d10(uVar19,*(int *)(lVar17 + 0x10) + *(int *)(uVar21 + 0x10),lVar28);
      return uVar19;
    }
    auVar44 = func_0x010ec648();
    lVar25 = auVar44._8_8_;
    *(ulong *)((long)pppppppuVar6 + -0x60) = uVar21;
    *(long *)((long)pppppppuVar6 + -0x50) = lVar17;
    *(long *)((long)pppppppuVar6 + -0x48) = lVar28;
    *(undefined1 **)((long)pppppppuVar6 + -0x40) = (undefined1 *)((long)pppppppuVar6 + -0x10);
    *(undefined **)((long)pppppppuVar6 + -0x38) = &UNK_0217852c;
    pppppppuVar38 = (undefined8 *******)((long)pppppppuVar6 + -0x40);
    ppppppuVar33 = (undefined8 ******)0x3d78000;
    if ((bRam0000000003d78488 & 1) == 0) {
      func_0x010ec578(0x97ef);
      bRam0000000003d78488 = 1;
    }
    if (lVar25 == 0) {
code_r0x02178598:
      if (((*(byte *)(_DAT_03dd6208 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dd6208 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar19 = func_0x02178994(lVar25);
      *(ulong *)(auVar44._0_8_ + 0x10) = uVar19;
      return uVar19;
    }
    if (((*(byte *)(_DAT_03dd6208 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dd6208 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    uVar19 = func_0x02178904(lVar25);
    if ((uVar19 & 1) != 0) goto code_r0x02178598;
    uVar21 = func_0x021e60e4(_DAT_03de0138,0);
    puVar39 = &UNK_021785fc;
    pppppppuVar6 = (undefined8 *******)((long)pppppppuVar6 + -0x60);
    lVar17 = _DAT_03dca2b0;
  } while( true );
code_r0x011f2784:
  if (uVar15 != 3) {
    if (*(long *)(uVar21 + 0xa0) == 0) goto code_r0x011f2dd4;
    puVar39 = (undefined *)func_0x01824308(*(long *)(uVar21 + 0xa0),_DAT_03d88dc8);
    if (*(long *)(uVar21 + 0xb0) == 0) goto code_r0x011f2dbc;
    uVar18 = func_0x0274ece0(*(long *)(uVar21 + 0xb0),uVar15,_DAT_03dd1c10);
    if (puVar39 == (undefined *)0x0) goto code_r0x011f2dd8;
    func_0x0135d18c(puVar39,uVar18,0);
  }
code_r0x011f27cc:
  if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
  if (lVar17 == 0) goto code_r0x011f2db8;
  uVar19 = func_0x0274ece0(lVar17,ppppppuVar35,_DAT_03dd1c10);
  if (uVar19 == 0) {
    do {
      func_0x010ec648();
code_r0x011f2db8:
      func_0x010ec648();
code_r0x011f2dbc:
      func_0x010ec648();
code_r0x011f2dc0:
      func_0x010ec648();
code_r0x011f2dc4:
      func_0x010ec648();
code_r0x011f2dc8:
      func_0x010ec648();
code_r0x011f2dcc:
      func_0x010ec648();
code_r0x011f2dd0:
      func_0x010ec648();
code_r0x011f2dd4:
      func_0x010ec648();
code_r0x011f2dd8:
      func_0x010ec648();
code_r0x011f2ddc:
      func_0x010ec648();
      plVar20 = plVar32;
      do {
        func_0x010ec614(ppppppuVar35,0);
        if (extraout_w1 != 1) {
          auVar44 = func_0x00e8b210();
          uVar34 = auVar44._0_8_;
          puStack_1d8 = &UNK_011f2e68;
          plVar32 = (long *)(auVar44._8_8_ & 0xffffffff);
          ppppppuStack_200 = ppppppuVar35;
          ppppppuStack_1f8 = ppppppuVar33;
          plStack_1f0 = plVar20;
          uStack_1e8 = uVar21;
          pppppppuStack_1e0 = pppppppuVar38;
          if ((bRam0000000003d700f4 & 1) == 0) {
            func_0x010ec578(0x862b);
            bRam0000000003d700f4 = 1;
          }
          ppppppuVar33 = (undefined8 ******)&DAT_03dc56d8;
          puStack_208 = (undefined *)0x0;
          if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          uVar19 = func_0x013e2f8c(plVar32,0);
          uVar21 = uVar34;
          pppppppuVar38 = &pppppppuStack_1e0;
          if ((uVar19 & 1) == 0) {
            ppppppuVar35 = (undefined8 ******)0x3d6f000;
            if (cRam0000000003d6ff31 == '\0') {
              func_0x010ec578(0xac0d);
              cRam0000000003d6ff31 = '\x01';
            }
            if (**(long **)(_DAT_03dc1a00 + 0xb8) != 0) {
              lVar17 = func_0x014c13f4(**(long **)(_DAT_03dc1a00 + 0xb8),plVar32,0);
              if (lVar17 != 0) goto code_r0x011f2f28;
              if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
                func_0x010ec624();
              }
              uVar19 = func_0x013e9590(plVar32,0);
              lVar17 = *(long *)(uVar34 + 0xb8);
              if (lVar17 != 0) {
                ppppppuVar35 = (undefined8 ******)&DAT_03d8c598;
                if ((uVar19 & 1) == 0) {
                  lVar17 = func_0x0274ece0(lVar17,1,_DAT_03d8c598);
                  if ((lVar17 != 0) && (uVar19 = func_0x02416ef0(lVar17,0), uVar19 != 0)) {
                    plVar20 = (long *)0x0;
                    puVar39 = &UNK_011f3270;
                    pppppppuVar6 = &pppppppuStack_210;
                    goto code_r0x02416928;
                  }
                }
                else {
                  lVar17 = func_0x0274ece0(lVar17,0,_DAT_03d8c598);
                  if ((lVar17 != 0) && (uVar19 = func_0x02416ef0(lVar17,0), uVar19 != 0)) {
                    plVar20 = (long *)0x0;
                    puVar39 = &UNK_011f311c;
                    pppppppuVar6 = &pppppppuStack_210;
                    goto code_r0x02416928;
                  }
                }
              }
            }
          }
          else {
code_r0x011f2f28:
            if (*(long *)(uVar34 + 0xb8) != 0) {
              ppppppuVar35 = (undefined8 ******)&DAT_03d8c598;
              lVar17 = func_0x0274ece0(*(long *)(uVar34 + 0xb8),1,_DAT_03d8c598);
              if ((lVar17 != 0) && (uVar19 = func_0x02416ef0(lVar17,0), uVar19 != 0)) {
                plVar20 = (long *)0x0;
                puVar39 = &UNK_011f2f60;
                pppppppuVar6 = &pppppppuStack_210;
                goto code_r0x02416928;
              }
            }
          }
          puVar23 = (undefined *)func_0x010ec648();
          puStack_238 = &DAT_03dc56d8;
          puStack_218 = &UNK_011f32a0;
          ppppppuStack_240 = ppppppuVar35;
          plStack_230 = plVar32;
          uStack_228 = uVar34;
          pppppppuStack_220 = &pppppppuStack_1e0;
          if ((bRam0000000003d700df & 1) == 0) {
            func_0x010ec578(0x8627);
            bRam0000000003d700df = 1;
          }
          lVar17 = func_0x0240d68c(puVar23,0);
          puStack_258 = puVar23;
          pppppppuStack_250 = &pppppppuStack_220;
          if ((((lVar17 == 0) || (lVar17 = func_0x02bfbc50(lVar17,_DAT_03d8dcd0,0), lVar17 == 0)) ||
              (puVar23 = (undefined *)func_0x01823c68(lVar17,_DAT_03da07d0),
              puVar23 == (undefined *)0x0)) ||
             (puStack_258 = puVar23, *(long *)(puVar23 + 0xf8) == 0)) {
            uVar19 = func_0x010ec648();
            puStack_268 = &DAT_03dc56d8;
            pppppppuStack_260 = (undefined8 *******)0x3d70000;
            puStack_248 = &UNK_011f33d8;
            uVar19 = uVar19 & 0xffffffff;
            pppppppuStack_290 = (undefined8 *******)unaff_x25;
            puStack_280 = unaff_x24;
            puStack_278 = puVar39;
            pppppppuStack_270 = (undefined8 *******)ppppppuVar35;
            if ((bRam0000000003d700e2 & 1) == 0) {
              func_0x010ec578(0x8605);
              bRam0000000003d700e2 = 1;
            }
            uVar21 = func_0x010ec640(_DAT_03dfe6d0);
            func_0x02bab9d0(uVar21,_DAT_03e04b10);
            uVar34 = 0xfffffff4;
            goto code_r0x011f3458;
          }
          uVar18 = 0;
          lVar17 = *(long *)(*(long *)(puVar23 + 0xf8) + 0x10);
          if (lVar17 == 0) {
            puStack_248 = &UNK_011f3328;
            uVar18 = func_0x010ec648(0,0);
            pppppppuStack_270 = (undefined8 *******)0x3d70000;
            puStack_258 = &UNK_0241415c;
            puStack_268 = puVar23;
            pppppppuStack_260 = &pppppppuStack_250;
            if ((bRam0000000003d7ad63 & 1) == 0) {
              pppppppuStack_260 = &pppppppuStack_250;
              func_0x010ec578(0xbc13);
              bRam0000000003d7ad63 = 1;
            }
            uVar21 = func_0x020e3b60(uVar18,0);
            plVar32 = (long *)func_0x020d9200(uVar18,0);
            if (plVar32 != (long *)0x0) {
              lVar25 = (**(code **)(*plVar32 + 0x2d0))(plVar32,*(undefined8 *)(*plVar32 + 0x2d8));
              auVar44._8_8_ = puStack_268;
              auVar44._0_8_ = pppppppuStack_270;
              pppppppuVar6 = &pppppppuStack_250;
              lVar17 = _DAT_03dc9bc0;
              pppppppuVar38 = pppppppuStack_260;
              puVar39 = puStack_258;
              goto code_r0x0217841c;
            }
            uVar19 = func_0x010ec648();
          }
          else {
            pppppppuStack_260 = (undefined8 *******)0x3d70000;
            puStack_248 = &UNK_011f3328;
            if ((bRam0000000003d7ad52 & 1) == 0) {
              func_0x010ec578(0x617c);
              bRam0000000003d7ad52 = 1;
              uVar18 = extraout_x1_00;
            }
            if (*(long *)(lVar17 + 0x18) != 0) {
              uVar19 = func_0x02bc4f88(*(long *)(lVar17 + 0x18),_DAT_03dc6730);
              *(undefined1 *)(lVar17 + 0x28) = 1;
              return uVar19;
            }
            lVar25 = func_0x010ec648(0,uVar18);
            puStack_280 = (undefined *)0x3d7a000;
            puStack_268 = &UNK_02412c1c;
            puStack_278 = (undefined *)lVar17;
            pppppppuStack_270 = &pppppppuStack_250;
            if ((bRam0000000003d7ad53 & 1) == 0) {
              func_0x010ec578(0x617b);
              bRam0000000003d7ad53 = 1;
            }
            if (*(long *)(lVar25 + 0x10) != 0) {
              uVar19 = func_0x02bc4f88(*(long *)(lVar25 + 0x10),_DAT_03dc6730);
              *(undefined1 *)(lVar25 + 0x28) = 1;
              return uVar19;
            }
            lVar17 = func_0x010ec648();
            pppppppuStack_2a0 = (undefined8 *******)0x3d7a000;
            puStack_288 = &UNK_02412c80;
            puVar39 = (undefined *)0x3d7a000;
            puStack_298 = (undefined *)lVar25;
            pppppppuStack_290 = &pppppppuStack_270;
            if ((bRam0000000003d7ad54 & 1) == 0) {
              func_0x010ec578(0x617d);
              bRam0000000003d7ad54 = 1;
            }
            if (*(char *)(lVar17 + 0x28) == '\0') {
code_r0x02412d08:
              return *(ulong *)(lVar17 + 0x20);
            }
            if (*(long *)(lVar17 + 0x20) != 0) {
              func_0x02bc4f88(*(long *)(lVar17 + 0x20),_DAT_03dc6730);
              if (*(long *)(lVar17 + 0x20) != 0) {
                puVar39 = &DAT_03dbd800;
                func_0x02bc4dcc(*(long *)(lVar17 + 0x20),*(undefined8 *)(lVar17 + 0x10),
                                _DAT_03dbd800);
                if (*(long *)(lVar17 + 0x20) != 0) {
                  func_0x02bc4dcc(*(long *)(lVar17 + 0x20),*(undefined8 *)(lVar17 + 0x18),
                                  _DAT_03dbd800);
                  *(undefined1 *)(lVar17 + 0x28) = 0;
                  goto code_r0x02412d08;
                }
              }
            }
            uVar19 = func_0x010ec648();
            puStack_2c8 = &DAT_03dc56d8;
            puStack_2a8 = &UNK_02412d1c;
            ppppppuStack_2d0 = ppppppuVar35;
            ppppppuStack_2c0 = (undefined8 ******)puVar39;
            uStack_2b8 = lVar17;
            pppppppuStack_2b0 = &pppppppuStack_290;
            if ((bRam0000000003d7ad55 & 1) == 0) {
              func_0x010ec578(0x617f);
              bRam0000000003d7ad55 = 1;
            }
            uVar18 = func_0x010ec640(_DAT_03da2198);
            func_0x02bc3f44(uVar18,_DAT_03dcb300);
            *(undefined8 *)(uVar19 + 0x10) = uVar18;
            uVar18 = func_0x010ec640(_DAT_03da2198);
            func_0x02bc3f44(uVar18,_DAT_03dcb300);
            *(undefined8 *)(uVar19 + 0x18) = uVar18;
            uVar18 = func_0x010ec640(_DAT_03da2198);
            func_0x02bc3f44(uVar18,_DAT_03dcb300);
            *(undefined8 *)(uVar19 + 0x20) = uVar18;
            *(undefined1 *)(uVar19 + 0x28) = 1;
          }
          return uVar19;
        }
        puVar26 = (undefined8 *)func_0x00e8b870();
        ppppppuVar35 = (undefined8 ******)*puVar26;
        func_0x00e8b2c0();
        plVar32 = plVar20;
code_r0x011f28d8:
        puVar39 = &DAT_03d8c438;
        ppppppuVar22 = (undefined8 ******)func_0x010ec630(ppppppuVar33,_DAT_03d8c438);
        if (ppppppuVar22 != (undefined8 ******)0x0) {
          pppppuVar27 = *ppppppuVar22;
          if ((ulong)*(ushort *)((long)pppppuVar27 + 0x126) != 0) {
            uVar19 = 0;
            ppppuVar31 = pppppuVar27[0x16] + 1;
            do {
              if (ppppuVar31[-1] == _DAT_03d8c438) {
                pppppuVar27 = pppppuVar27 + (ulong)*(uint *)ppppuVar31 * 2 + 0x26;
                goto code_r0x011f2948;
              }
              uVar19 = uVar19 + 1;
              ppppuVar31 = ppppuVar31 + 2;
            } while (uVar19 < *(ushort *)((long)pppppuVar27 + 0x126));
          }
          pppppuVar27 = (undefined8 *****)func_0x0109c4b4(ppppppuVar22,_DAT_03d8c438,0);
code_r0x011f2948:
          (*(code *)*pppppuVar27)(ppppppuVar22,pppppuVar27[1]);
          ppppppuVar33 = ppppppuVar22;
        }
        plVar20 = plVar32;
      } while (ppppppuVar35 != (undefined8 ******)0x0);
      puVar39 = &DAT_03dc0ee8;
      ppppppuVar35 = (undefined8 ******)&DAT_03de49f0;
      unaff_x24 = (undefined *)0x0;
      do {
        if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
        if ((lVar17 == 0) || (lVar17 = *(long *)(lVar17 + 0x68), lVar17 == 0))
        goto code_r0x011f2da4;
        uVar15 = (uint)unaff_x24;
        if (*(int *)(lVar17 + 0x18) <= (int)uVar15) break;
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar19 = func_0x01581f90(*(undefined2 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x28),0);
        ppppppuVar33 = (undefined8 ******)(uVar19 & 0xffffffff);
        if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc0ee8);
        }
        lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
        if ((lVar17 == 0) ||
           (unaff_x25 = *(undefined8 *******)(lVar17 + 0x68), unaff_x25 == (undefined8 ******)0x0))
        goto code_r0x011f2da4;
        if (*(uint *)(unaff_x25 + 3) <= uVar15) {
          func_0x01abe3a0(0);
        }
        unaff_x24 = (undefined *)(ulong)(uVar15 + 1);
      } while (*(int *)((long)unaff_x25[2] + (long)(int)uVar15 * 4 + 0x20) !=
               (int)(short)ppppppuVar33);
      if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar4 = *(ushort *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x28);
      ppppppuVar33 = (undefined8 ******)(ulong)uVar4;
      if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03dc0ee8);
      }
      uVar15 = func_0x014d7308(0);
      switch((int)plVar32) {
      case 1:
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
        if (lVar17 != 0) {
          ppppppuVar33 = (undefined8 ******)&DAT_03dd1c10;
          lVar17 = func_0x0274ece0(lVar17,1,_DAT_03dd1c10);
          if ((lVar17 != 0) && (uVar19 = func_0x02416ef0(lVar17,0), uVar19 != 0)) {
            plVar20 = (long *)0x1;
            puVar39 = &UNK_011f2af8;
            goto code_r0x02416928;
          }
        }
        break;
      default:
        goto code_r0x011dd33c;
      case 4:
        plVar32 = (long *)(ulong)uVar15;
        if (*(long *)(uVar21 + 0x100) != 0) {
          uVar19 = func_0x02bb8dd8(*(long *)(uVar21 + 0x100),4,_DAT_03df96a0);
          if ((uVar19 & 1) != 0) goto code_r0x011dd33c;
          if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          func_0x011fbb2c(uVar21,*(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),
                          (uint)uVar4 == (uVar15 & 0xffff));
          lVar17 = *(long *)(uVar21 + 0x100);
          if (lVar17 != 0) {
            uVar18 = 4;
code_r0x011f2d4c:
            func_0x02bb8974(lVar17,uVar18,_DAT_03dffcb8);
            goto code_r0x011dd33c;
          }
        }
        break;
      case 5:
        if (*(long *)(uVar21 + 0x100) != 0) {
          uVar19 = func_0x02bb8dd8(*(long *)(uVar21 + 0x100),5,_DAT_03df96a0);
          if ((uVar19 & 1) != 0) goto code_r0x011dd33c;
          func_0x011f4cb4(uVar21);
          lVar17 = *(long *)(uVar21 + 0x100);
          if (lVar17 != 0) {
            uVar18 = 5;
            goto code_r0x011f2d4c;
          }
        }
        break;
      case 6:
        if (*(long *)(uVar21 + 0x100) != 0) goto code_r0x011f2d60;
      }
code_r0x011f2da4:
      func_0x010ec648();
code_r0x011f2da8:
      func_0x010ec784();
code_r0x011f2dac:
      func_0x010ec648();
code_r0x011f2db0:
      func_0x010ec648();
    } while( true );
  }
  plVar20 = (long *)0x0;
  puVar39 = &UNK_011f2810;
  pppppppuVar6 = (undefined8 *******)&uStack_1d0;
  goto code_r0x02416928;
code_r0x011f3458:
  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
  if (lVar17 == 0) {
code_r0x011f3528:
    auVar45 = func_0x010ec648();
    puStack_2d8 = &DAT_03d9b270;
    ppppppuStack_2d0 = (undefined8 ******)&DAT_03dc56d8;
    puStack_2c8 = &DAT_03dc0ee8;
    puStack_298 = &UNK_011f352c;
    puStack_2f0 = unaff_x27;
    pppppppuStack_2e0 = unaff_x26;
    ppppppuStack_2c0 = ppppppuVar35;
    uStack_2b8 = uVar34;
    pppppppuStack_2b0 = (undefined8 *******)uVar21;
    puStack_2a8 = (undefined *)uVar19;
    pppppppuStack_2a0 = &pppppppuStack_250;
    if ((bRam0000000003d700e4 & 1) == 0) {
      func_0x010ec578(0x85ef);
      bRam0000000003d700e4 = 1;
    }
    uStack_2e8 = 0;
    uStack_2f8 = 0;
    plVar32 = (long *)func_0x010ec640(_DAT_03d94188);
    func_0x014ebc34(plVar32,0);
    if (plVar32 != (long *)0x0) {
      *(undefined1 (*) [12])(plVar32 + 2) = auVar45;
      lVar17 = func_0x02416e08(_DAT_03db04b0,0);
      if (((((lVar17 != 0) && (lVar17 = func_0x02416858(lVar17,0), lVar17 != 0)) &&
           (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dc0360,0), lVar17 != 0)) &&
          ((ppppppuVar33 = (undefined8 ******)func_0x0240d6cc(lVar17,0),
           ppppppuVar33 != (undefined8 ******)0x0 &&
           (lVar17 = func_0x02416858(ppppppuVar33,0), lVar17 != 0)))) &&
         (lVar17 = func_0x02bfbc50(lVar17,_DAT_03da5c10,0), lVar17 != 0)) {
        uVar21 = func_0x0240d6cc(lVar17,0);
        lVar17 = plVar32[3];
        if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc56d8);
        }
        sVar9 = func_0x013e1e30((int)lVar17,0);
        if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc0ee8);
        }
        lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
        if (lVar17 != 0) {
          sVar10 = func_0x014d55f8(lVar17,0);
          lVar17 = func_0x02416858(ppppppuVar33,0);
          if ((lVar17 != 0) && (lVar17 = func_0x02bfbc50(lVar17,_DAT_03da1940,0), lVar17 != 0)) {
            plVar20 = (long *)func_0x01823c68(lVar17,_DAT_03db0760);
            pppppppuVar38 = &pppppppuStack_2a0;
            if (sVar9 == sVar10) {
              if (((*(ushort *)(_DAT_03df6370 + 0x12e) >> 9 & 1) != 0) &&
                 (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                func_0x010ec624(_DAT_03df6370);
              }
              lVar17 = func_0x014c38d0(_DAT_03da54e8,0);
              if ((lVar17 != 0) && (uVar18 = func_0x02183048(lVar17,0), plVar20 != (long *)0x0)) {
                (**(code **)(*plVar20 + 0x5e0))(plVar20,uVar18,*(undefined8 *)(*plVar20 + 0x5e8));
                func_0x011e93a0();
                if (uVar21 != 0) {
                  plVar20 = (long *)0x1;
                  pppppppuVar6 = (undefined8 *******)auStack_300;
                  uVar19 = uVar21;
                  puVar39 = &UNK_011f3760;
                  goto code_r0x02416928;
                }
              }
            }
            else {
              if (((*(ushort *)(_DAT_03df6370 + 0x12e) >> 9 & 1) != 0) &&
                 (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                func_0x010ec624(_DAT_03df6370);
              }
              lVar17 = func_0x014c38d0(_DAT_03d8f990,0);
              if ((lVar17 != 0) && (uVar18 = func_0x02183048(lVar17,0), plVar20 != (long *)0x0)) {
                (**(code **)(*plVar20 + 0x5e0))(plVar20,uVar18,*(undefined8 *)(*plVar20 + 0x5e8));
                if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                if ((lVar17 != 0) && (lVar17 = *(long *)(lVar17 + 0x238), lVar17 != 0)) {
                  uVar19 = func_0x0285bd24(lVar17,(int)plVar32[3],_DAT_03dfc800);
                  if ((uVar19 & 1) == 0) {
                    lVar17 = func_0x010ec640(_DAT_03dccee8);
                    func_0x014ebfa4(lVar17,0);
                    if (lVar17 != 0) {
                      *(long **)(lVar17 + 0x18) = plVar32;
                      iVar13 = func_0x0115e408((int)plVar32[3],0);
                      *(int *)(lVar17 + 0x10) = iVar13;
                      if (iVar13 < 0) {
                        lVar17 = func_0x02416858(ppppppuVar33,0);
                        if (((lVar17 != 0) &&
                            (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dfcc50,0), lVar17 != 0)) &&
                           (uVar19 = func_0x0240d6cc(lVar17,0), uVar19 != 0)) {
                          plVar20 = (long *)0x0;
                          pppppppuVar6 = (undefined8 *******)auStack_300;
                          puVar39 = &UNK_011f4418;
                          goto code_r0x02416928;
                        }
                      }
                      else {
                        if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
                          func_0x010ec624();
                        }
                        lVar25 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                        if ((lVar25 != 0) && (lVar28 = *(long *)(lVar25 + 0x220), lVar28 != 0)) {
                          uVar15 = *(uint *)(lVar17 + 0x10);
                          if (*(uint *)(lVar28 + 0x18) <= uVar15) {
                            func_0x01abe3a0(0);
                            lVar25 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                            if (lVar25 == 0) goto code_r0x011f4600;
                          }
                          lVar17 = *(long *)(*(long *)(lVar28 + 0x10) + (long)(int)uVar15 * 8 + 0x20
                                            );
                          if ((lVar17 != 0) && (*(long *)(lVar25 + 0x218) != 0)) {
                            func_0x0285b9b4(*(long *)(lVar25 + 0x218),*(undefined4 *)(lVar17 + 0x18)
                                            ,_DAT_03dc8190);
                            uVar18 = func_0x017d2698(4,0);
                            iVar13 = func_0x0115f52c(uVar18,0);
                            lVar25 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                            if (lVar25 != 0) {
                              uVar18 = *(undefined8 *)(lVar25 + 0x4b0);
                              uVar36 = *(undefined8 *)(lVar17 + 0x20);
                              if (((*(byte *)(_DAT_03dca978 + 0x12f) >> 1 & 1) != 0) &&
                                 (*(int *)(_DAT_03dca978 + 0xe0) == 0)) {
                                func_0x010ec624();
                              }
                              uStack_2f8 = func_0x022f1c0c(uVar18,uVar36,0);
                              iVar16 = func_0x01abe9c8(&uStack_2f8,0);
                              uStack_2e8 = CONCAT44(uStack_2e8._4_4_,iVar13 - iVar16);
                              if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                                 (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                                func_0x010ec624(_DAT_03df6370);
                              }
                              lVar17 = func_0x014c38d0(_DAT_03d9c1c8,0);
                              uVar18 = func_0x020a4ea0(&uStack_2e8,0);
                              if (lVar17 != 0) {
                                plVar32 = (long *)func_0x021834e0(lVar17,_DAT_03d90700,uVar18,0);
                                lVar17 = func_0x02416858(ppppppuVar33,0);
                                if (((lVar17 != 0) &&
                                    (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dfcc50,0), lVar17 != 0))
                                   && (uVar19 = func_0x0240d6cc(lVar17,0), uVar19 != 0)) {
                                  plVar20 = (long *)0x1;
                                  pppppppuVar6 = (undefined8 *******)auStack_300;
                                  puVar39 = &UNK_011f3d30;
                                  goto code_r0x02416928;
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                  else {
                    lVar17 = func_0x02416858(ppppppuVar33,0);
                    if (((lVar17 != 0) &&
                        (lVar17 = func_0x02bfbc50(lVar17,_DAT_03dfcc50,0), lVar17 != 0)) &&
                       (uVar19 = func_0x0240d6cc(lVar17,0), uVar19 != 0)) {
                      plVar20 = (long *)0x0;
                      pppppppuVar6 = (undefined8 *******)auStack_300;
                      puVar39 = &UNK_011f39f0;
                      goto code_r0x02416928;
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
code_r0x011f4600:
    func_0x010ec648();
    puStack_308 = &UNK_011f4604;
    pppppppuStack_310 = &pppppppuStack_2a0;
    if ((bRam0000000003d700e5 & 1) == 0) {
      func_0x010ec578(0x85f3);
      bRam0000000003d700e5 = 1;
    }
    if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar17 = *(long *)(*(long *)(_DAT_03de49f0 + 0xb8) + 8);
    if (((((lVar17 == 0) || (lVar17 = func_0x0274ece0(lVar17,0,_DAT_03dd1c10), lVar17 == 0)) ||
         (lVar17 = func_0x02416858(lVar17,0), lVar17 == 0)) ||
        ((lVar17 = func_0x02bfbc50(lVar17,_DAT_03da5ff0,0), lVar17 == 0 ||
         (lVar17 = func_0x0240d6cc(lVar17,0), lVar17 == 0)))) ||
       ((lVar25 = func_0x02416858(lVar17,0), lVar25 == 0 ||
        (lVar25 = func_0x02bfbc50(lVar25,_DAT_03da15e0,0), lVar25 == 0)))) goto code_r0x011f4c94;
    lVar25 = func_0x0240d6cc(lVar25,0);
    if (((*(byte *)(_DAT_03db16e0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03db16e0 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03db16e0);
    }
    lVar28 = *(long *)(*(long *)(_DAT_03db16e0 + 0xb8) + 0xb0);
    if (lVar28 == 0) goto code_r0x011f4c94;
    if (*(uint *)(lVar28 + 0x18) < 0x15) goto code_r0x011f4c88;
    lVar28 = *(long *)(lVar28 + 0xc0);
    uVar11 = *(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24);
    if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc56d8 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    uVar15 = func_0x013e41d4(uVar11,0,0);
    lVar24 = func_0x01824308(lVar17,_DAT_03dd7740);
    if ((lVar24 == 0) ||
       (alStack_3a0[0] = lVar17, fVar43 = (float)func_0x025e5088(lVar24,0), lVar28 == 0))
    goto code_r0x011f4c94;
    uVar19 = (ulong)(uint)(fVar43 / 7.0);
    uVar12 = 0;
    goto code_r0x011f47dc;
  }
  ppppppuVar35 = (undefined8 ******)func_0x022ef448(lVar17 + 0x4b0,uVar34,0);
  if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
    func_0x010ec624(_DAT_03dc56d8);
  }
  func_0x013e52a8(uVar19,ppppppuVar35,0);
  lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
  if (lVar17 == 0) goto code_r0x011f3528;
  uVar18 = func_0x022ef448(lVar17 + 0x4b0,uVar34,0);
  fVar43 = (float)func_0x013e59cc(uVar19,uVar18,0);
  if (uVar21 == 0) goto code_r0x011f3528;
  func_0x02bac6a0((double)fVar43,uVar21,_DAT_03d9b270);
  uVar15 = (int)uVar34 + 1;
  uVar34 = (ulong)uVar15;
  if (uVar15 == 0) {
    return uVar21;
  }
  goto code_r0x011f3458;
code_r0x011f47dc:
  if (*(uint *)(lVar28 + 0x18) <= uVar12) {
code_r0x011f4c88:
    uVar18 = func_0x010ec670();
    func_0x010ec614(uVar18,0);
code_r0x011f4c94:
    func_0x010ec648();
    if (extraout_w1_00 < 6) {
      return (ulong)(6 - extraout_w1_00);
    }
    return 0;
  }
  lVar17 = *(long *)(lVar28 + (long)(int)uVar12 * 8 + 0x20);
  if ((lVar17 == 0) || (lVar17 = *(long *)(lVar17 + 0x10), lVar17 == 0)) goto code_r0x011f4c94;
  if ((*(int *)(lVar17 + 0x18) == 0) || (*(int *)(lVar17 + 0x18) == 1)) goto code_r0x011f4c88;
  uVar1 = *(uint *)(lVar17 + 0x20);
  uVar2 = *(uint *)(lVar17 + 0x24);
  if (((*(byte *)(_DAT_03db16e0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03db16e0 + 0xe0) == 0)) {
    uVar19 = func_0x010ec624(uVar19);
  }
  lVar17 = *(long *)(*(long *)(_DAT_03db16e0 + 0xb8) + 0xb0);
  if (lVar17 == 0) goto code_r0x011f4c94;
  if (*(uint *)(lVar17 + 0x18) < 0x15) goto code_r0x011f4c88;
  lVar17 = *(long *)(lVar17 + 0xc0);
  if (lVar17 == 0) goto code_r0x011f4c94;
  if (*(uint *)(lVar17 + 0x18) <= uVar12) goto code_r0x011f4c88;
  lVar24 = *(long *)(*(long *)(_DAT_03db16e0 + 0xb8) + 0x60);
  if (lVar24 == 0) goto code_r0x011f4c94;
  if ((**(uint **)(lVar24 + 0x10) <= uVar2) ||
     (lVar30 = *(long *)(*(uint **)(lVar24 + 0x10) + 4), (uint)lVar30 <= uVar1))
  goto code_r0x011f4c88;
  uVar34 = _DAT_03db16e0;
  if ((*(uint *)(lVar24 + ((long)(int)uVar1 + lVar30 * (int)uVar2) * 4 + 0x20) & uVar15) != 0) {
    lVar17 = *(long *)(lVar17 + (long)(int)uVar12 * 8 + 0x20);
    uVar21 = 0;
    plVar32 = (long *)0x1;
    bVar37 = 100;
    do {
      uVar5 = (int)plVar32 << (uVar21 != 0);
      plVar32 = (long *)(ulong)uVar5;
      bVar3 = bVar37;
      if ((uVar5 & uVar15) != 0) {
        if (((*(byte *)(uVar34 + 0x12f) >> 1 & 1) != 0) && (*(int *)(uVar34 + 0xe0) == 0)) {
          uVar19 = func_0x010ec624();
          uVar34 = _DAT_03db16e0;
        }
        lVar24 = *(long *)(*(long *)(uVar34 + 0xb8) + 0x98);
        if (lVar24 == 0) goto code_r0x011f4c94;
        puVar29 = *(uint **)(lVar24 + 0x10);
        if (((*puVar29 <= uVar21) || ((uint)*(long *)(puVar29 + 4) <= uVar2)) ||
           ((uint)*(long *)(puVar29 + 8) <= uVar1)) goto code_r0x011f4c88;
        bVar3 = *(byte *)(lVar24 + (long)(int)uVar1 +
                                   *(long *)(puVar29 + 8) *
                                   ((long)(int)uVar2 + *(long *)(puVar29 + 4) * uVar21) + 0x20);
        if (bVar37 <= bVar3) {
          bVar3 = bVar37;
        }
      }
      bVar37 = bVar3;
      bVar7 = uVar21 < 0xf;
      uVar21 = uVar21 + 1;
    } while (bVar7);
    if ((lVar17 == 0) || (lVar17 = *(long *)(lVar17 + 0x10), lVar17 == 0)) goto code_r0x011f4c94;
    if (*(int *)(lVar17 + 0x18) == 0) goto code_r0x011f4c88;
    ppppppuVar33 = (undefined8 ******)(ulong)uVar15;
    pppppppuVar38 = &pppppppuStack_310;
    if (bVar37 == 0) {
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar19 = func_0x018247e0(lVar25,_DAT_03dd47d0);
      if (uVar19 == 0) goto code_r0x011f4c94;
      lVar17 = func_0x02416858(uVar19,0);
      uVar18 = func_0x02416858(alStack_3a0[0],0);
      if (lVar17 == 0) goto code_r0x011f4c94;
      func_0x02bfab68(lVar17,uVar18,0);
      lVar17 = func_0x02416858(uVar19,0);
      if (((lVar25 == 0) || (lVar25 = func_0x02416858(lVar25,0), lVar25 == 0)) ||
         (func_0x02bfa830(lVar25,0), lVar17 == 0)) goto code_r0x011f4c94;
      func_0x02bfa8e0(lVar17,0);
      lVar17 = func_0x02416858(uVar19,0);
      uStack_384 = uVar12;
      uVar18 = func_0x010ec634(_DAT_03de08a8,&uStack_384);
      uVar18 = func_0x02183df8(_DAT_03d99890,uVar18,0);
      if (lVar17 == 0) goto code_r0x011f4c94;
      func_0x025db6a0(lVar17,uVar18,0);
      plVar20 = (long *)0x1;
      pppppppuVar6 = (undefined8 *******)alStack_3a0;
      puVar39 = &UNK_011f4be4;
      goto code_r0x02416928;
    }
    if (bVar37 < 0xf) {
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar19 = func_0x018247e0(lVar25,_DAT_03dd47d0);
      if (uVar19 == 0) goto code_r0x011f4c94;
      lVar17 = func_0x02416858(uVar19,0);
      uVar18 = func_0x02416858(alStack_3a0[0],0);
      if (lVar17 == 0) goto code_r0x011f4c94;
      func_0x02bfab68(lVar17,uVar18,0);
      lVar17 = func_0x02416858(uVar19,0);
      if (((lVar25 == 0) || (lVar25 = func_0x02416858(lVar25,0), lVar25 == 0)) ||
         (func_0x02bfa830(lVar25,0), lVar17 == 0)) goto code_r0x011f4c94;
      func_0x02bfa8e0(lVar17,0);
      lVar17 = func_0x02416858(uVar19,0);
      uStack_384 = uVar12;
      uVar18 = func_0x010ec634(_DAT_03de08a8,&uStack_384);
      uVar18 = func_0x02183df8(_DAT_03d99890,uVar18,0);
      if (lVar17 == 0) goto code_r0x011f4c94;
      func_0x025db6a0(lVar17,uVar18,0);
      plVar20 = (long *)0x1;
      pppppppuVar6 = (undefined8 *******)alStack_3a0;
      puVar39 = &UNK_011f4a8c;
      goto code_r0x02416928;
    }
  }
  bVar7 = 9 < uVar12;
  uVar12 = uVar12 + 1;
  if (bVar7) {
    return uVar34;
  }
  goto code_r0x011f47dc;
code_r0x011f2d60:
  uVar19 = func_0x02bb8dd8(*(long *)(uVar21 + 0x100),6,_DAT_03df96a0);
  if ((uVar19 & 1) == 0) {
    func_0x011e7ff8(uVar21);
  }
code_r0x011dd33c:
  ppppppuVar33 = ppppppuStack_188;
  ppppppuVar35 = ppppppuStack_190;
  if ((bRam0000000003d700f6 & 1) == 0) {
    func_0x010ec578(0x861f);
    bRam0000000003d700f6 = 1;
  }
  if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar17 = *(long *)(_DAT_03de49f0 + 0xb8);
  pppppppuVar38 = &pppppppuStack_170;
  if (*(char *)(lVar17 + 0x20) == '\0') {
    uVar19 = _DAT_03de49f0;
    if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03de49f0 + 0xe0) == 0))
    {
      uVar19 = func_0x010ec624();
      lVar17 = *(long *)(_DAT_03de49f0 + 0xb8);
    }
    if ((*(byte *)(lVar17 + 0x21) & 1) != 0) {
      return uVar19;
    }
    if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar17 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
    if (lVar17 != 0) {
      uVar11 = func_0x014d55f8(lVar17,0);
      ppppppuVar35 = (undefined8 ******)0x3d6f000;
      if (cRam0000000003d6ff31 == '\0') {
        func_0x010ec578(0xac0d);
        cRam0000000003d6ff31 = '\x01';
      }
      if (**(long **)(_DAT_03dc1a00 + 0xb8) != 0) {
        lVar17 = *(long *)(**(long **)(_DAT_03dc1a00 + 0xb8) + 0x20);
        if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        ppppppuVar33 = (undefined8 ******)0x0;
        if (lVar17 != 0) {
          uVar15 = func_0x018af3f8(lVar17,*(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),
                                   uVar11,0);
          ppppppuVar33 = (undefined8 ******)(ulong)uVar15;
          if (cRam0000000003d6ff31 == '\0') {
            func_0x010ec578(0xac0d);
            cRam0000000003d6ff31 = '\x01';
          }
          if (((**(long **)(_DAT_03dc1a00 + 0xb8) != 0) &&
              (lVar17 = *(long *)(**(long **)(_DAT_03dc1a00 + 0xb8) + 0x20), lVar17 != 0)) &&
             (lVar17 = *(long *)(lVar17 + 0x18), lVar17 != 0)) {
            uVar12 = func_0x0163c250(lVar17,*(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),
                                     (int)(short)uVar11,0);
            if (cRam0000000003d6ff31 == '\0') {
              func_0x010ec578(0xac0d);
              cRam0000000003d6ff31 = '\x01';
            }
            if (**(long **)(_DAT_03dc1a00 + 0xb8) != 0) {
              ppppppuVar22 = (undefined8 ******)
                             func_0x014c13f4(**(long **)(_DAT_03dc1a00 + 0xb8),
                                             *(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24)
                                             ,0);
              if ((*(long *)(uVar21 + 0xb8) != 0) &&
                 (uVar19 = func_0x0274ece0(*(long *)(uVar21 + 0xb8),9,_DAT_03d8c598),
                 ppppppuVar35 = ppppppuVar22, uVar19 != 0)) {
                plVar20 = (long *)(ulong)((uint)(ppppppuVar22 == (undefined8 ******)0x0) &
                                         ((uVar15 | uVar12) ^ 0xffffffff));
                puVar39 = &UNK_011dd804;
                pppppppuVar6 = (undefined8 *******)&puStack_1a0;
                plVar32 = plVar20;
                goto code_r0x02416928;
              }
            }
          }
        }
      }
    }
  }
  else {
    ppppppuVar33 = (undefined8 ******)0x3d6f000;
    if (cRam0000000003d6ff31 == '\0') {
      func_0x010ec578(0xac0d);
      cRam0000000003d6ff31 = '\x01';
    }
    ppppppuVar35 = (undefined8 ******)&DAT_03dc1a00;
    if (**(long **)(_DAT_03dc1a00 + 0xb8) != 0) {
      plVar32 = *(long **)(**(long **)(_DAT_03dc1a00 + 0xb8) + 0x20);
      if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      if (plVar32 != (long *)0x0) {
        uVar19 = func_0x018afab8(plVar32,*(undefined4 *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),0);
        if ((uVar19 & 1) == 0) {
          if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          if (*(char *)(*(long *)(_DAT_03de49f0 + 0xb8) + 0x21) == '\0') {
            if ((*(long *)(uVar21 + 0xb8) != 0) &&
               (uVar19 = func_0x0274ece0(*(long *)(uVar21 + 0xb8),0x11,_DAT_03d8c598), uVar19 != 0))
            {
              plVar20 = (long *)0x1;
              puVar39 = &UNK_011dd62c;
              pppppppuVar6 = (undefined8 *******)&puStack_1a0;
              goto code_r0x02416928;
            }
          }
          else if ((*(long *)(uVar21 + 0xb8) != 0) &&
                  (uVar19 = func_0x0274ece0(*(long *)(uVar21 + 0xb8),0x12,_DAT_03d8c598),
                  uVar19 != 0)) {
            plVar20 = (long *)0x0;
            pppppppuVar6 = (undefined8 *******)&plStack_160;
            uVar21 = uStack_178;
            plVar32 = plStack_180;
            ppppppuVar33 = ppppppuStack_188;
            pppppppuVar38 = pppppppuStack_170;
            puVar39 = puStack_168;
            goto code_r0x02416928;
          }
        }
        else {
          if (cRam0000000003d6ff31 == '\0') {
            func_0x010ec578(0xac0d);
            cRam0000000003d6ff31 = '\x01';
          }
          if (**(long **)(_DAT_03dc1a00 + 0xb8) != 0) {
            lVar17 = *(long *)(**(long **)(_DAT_03dc1a00 + 0xb8) + 0x20);
            if (((*(byte *)(_DAT_03de49f0 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03de49f0 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            if (lVar17 != 0) {
              uVar18 = func_0x018af760(lVar17,*(undefined4 *)
                                               (*(long *)(_DAT_03de49f0 + 0xb8) + 0x24),0);
              if (((*(byte *)(_DAT_03de6a60 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03de6a60 + 0xe0) == 0)) {
                func_0x010ec624(_DAT_03de6a60);
              }
              puVar26 = *(undefined8 **)(_DAT_03de6a60 + 0xb8);
              ppppppuVar33 = (undefined8 ******)puVar26[0xb];
              if (ppppppuVar33 == (undefined8 ******)0x0) {
                if (((*(byte *)(_DAT_03de6a60 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03de6a60 + 0xe0) == 0)) {
                  func_0x010ec624(_DAT_03de6a60);
                  puVar26 = *(undefined8 **)(_DAT_03de6a60 + 0xb8);
                }
                ppppppuVar35 = (undefined8 ******)*puVar26;
                ppppppuVar33 = (undefined8 ******)func_0x010ec640(_DAT_03df1b40);
                func_0x02ba2534(ppppppuVar33,ppppppuVar35,_DAT_03dc2468,_DAT_03d8a9f0);
                *(undefined8 *******)(*(long *)(_DAT_03de6a60 + 0xb8) + 0x58) = ppppppuVar33;
              }
              uVar18 = func_0x0142987c(uVar18,ppppppuVar33,_DAT_03df7918);
              uVar19 = func_0x020b4670(uVar18,_DAT_03de6590);
              if ((int)uVar19 < 1) {
                return uVar19;
              }
              if (*(long *)(uVar21 + 0xb8) != 0) {
                uVar19 = func_0x0274ece0(*(long *)(uVar21 + 0xb8),0x11,_DAT_03d8c598);
                if (uVar19 != 0) {
                  plVar20 = (long *)0x0;
                  puVar39 = &UNK_011dd580;
                  pppppppuVar6 = (undefined8 *******)&puStack_1a0;
                  plVar32 = (long *)&DAT_03d8c598;
                  goto code_r0x02416928;
                }
              }
            }
          }
        }
      }
    }
  }
  uVar19 = func_0x010ec648();
  ppppppuStack_1a8 = (undefined8 ******)&UNK_011dd908;
  uStack_1d0 = unaff_d8;
  uStack_1c8 = ppppppuVar33;
  pppppppuStack_1b0 = &pppppppuStack_170;
  if ((bRam0000000003d700ac & 1) == 0) {
    func_0x010ec578(0x85d1);
    bRam0000000003d700ac = 1;
  }
  ppppppuVar33 = (undefined8 ******)&DAT_03dc0ee8;
  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  ppppppuVar22 = (undefined8 ******)
                 (extraout_d0 / *(double *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 0x58));
  if ((double)ppppppuVar22 <= 0.0) {
    ppppppuVar22 = (undefined8 ******)0x0;
  }
  if (((extraout_x1 & 1) != 0) || ((double)ppppppuVar22 <= *(double *)(uVar19 + 0x1d0))) {
    plVar32 = *(long **)(uVar19 + 0x60);
    func_0x012e013c(_DAT_03dad308,0);
    if (plVar32 != (long *)0x0) {
      (**(code **)(*plVar32 + 0x2a0))(plVar32,*(undefined8 *)(*plVar32 + 0x2a8));
      lVar17 = *(long *)(uVar19 + 0x70);
      if (lVar17 != 0) {
        if ((double)ppppppuVar22 < (double)*(float *)(uVar19 + 0x80)) goto code_r0x011dda18;
        uVar18 = 1;
        goto code_r0x011dda24;
      }
    }
  }
  else {
    plVar32 = *(long **)(uVar19 + 0x60);
    func_0x012e013c(_DAT_03d933a8,0);
    if (plVar32 != (long *)0x0) {
      (**(code **)(*plVar32 + 0x2a0))(plVar32,*(undefined8 *)(*plVar32 + 0x2a8));
      lVar17 = *(long *)(uVar19 + 0x70);
      if (lVar17 != 0) {
code_r0x011dda18:
        uVar18 = 0;
code_r0x011dda24:
        uVar21 = func_0x02271548(lVar17,uVar18,0);
        if (((double)ppppppuVar22 <= -1.0) || (1000000000.0 <= (double)ppppppuVar22)) {
          return uVar21;
        }
        if (*(long *)(uVar19 + 0x1e0) != 0) {
          *(int *)(*(long *)(uVar19 + 0x1e0) + 0x20) = (int)(double)ppppppuVar22;
          plVar20 = *(long **)(uVar19 + 0x60);
          uVar18 = func_0x012e4c60(ppppppuVar22,1,0);
          uVar19 = 0;
          if (plVar20 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x011dda94. Too many branches */
                    /* WARNING: Treating indirect jump as call */
            uVar19 = (**(code **)(*plVar20 + 0x5e0))
                               (plVar20,uVar18,*(undefined8 *)(*plVar20 + 0x5e8));
            return uVar19;
          }
        }
      }
    }
  }
  lVar17 = func_0x010ec648();
  pppppppuVar6 = &ppppppuStack_200;
  puStack_1d8 = &UNK_011ddab0;
  ppppppuStack_200 = (undefined8 ******)unaff_d9;
  ppppppuStack_1f8 = ppppppuVar22;
  plStack_1f0 = plVar32;
  uStack_1e8 = uVar19;
  pppppppuStack_1e0 = &pppppppuStack_1b0;
  if ((bRam0000000003d700ad & 1) == 0) {
    func_0x010ec578(0x85ce);
    bRam0000000003d700ad = 1;
  }
  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  plVar32 = *(long **)(lVar17 + 0xf8);
  dVar42 = *(double *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 0x58);
  func_0x012e013c(_DAT_03dad308,0);
  if (plVar32 == (long *)0x0) {
code_r0x011ddbbc:
    auVar44 = func_0x010ec648();
    pppppppuStack_220 = &pppppppuStack_210;
    puStack_208 = &UNK_011ddbc0;
    if ((auVar44._8_8_ != 0) && (lVar25 = *(long *)(auVar44._0_8_ + 0x1e0), lVar25 != 0)) {
      *(undefined2 *)(lVar25 + 0x24) = 0;
      return auVar44._0_8_;
    }
    pppppppuStack_210 = &pppppppuStack_1e0;
    auVar44 = func_0x010ec648();
    puStack_218 = &UNK_011ddbe4;
    plStack_230 = (long *)lVar17;
    pppppppuVar38 = &pppppppuStack_210;
    if (auVar44._8_8_ != 0) {
      plVar32 = *(long **)(auVar44._0_8_ + 0x60);
      uVar18 = func_0x012e4c60((double)*(int *)(auVar44._8_8_ + 0x20),1,0);
      pppppppuVar38 = pppppppuStack_220;
      if (plVar32 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x011ddc2c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar19 = (**(code **)(*plVar32 + 0x5e0))(plVar32,uVar18,*(undefined8 *)(*plVar32 + 0x5e8));
        return uVar19;
      }
    }
    pppppppuStack_220 = pppppppuVar38;
    auVar45 = func_0x010ec648();
    *(int *)(auVar45._0_8_ + 0x10c) = auVar45._8_4_;
    return auVar45._0_8_;
  }
  (**(code **)(*plVar32 + 0x2a0))(plVar32,*(undefined8 *)(*plVar32 + 0x2a8));
  if (*(long *)(lVar17 + 0xf0) == 0) goto code_r0x011ddbbc;
  dVar42 = extraout_d0_00 / dVar42;
  if (dVar42 <= 0.0) {
    dVar42 = 0.0;
  }
  uVar19 = func_0x02271548(*(long *)(lVar17 + 0xf0),0.0 < dVar42,0);
  if ((dVar42 <= -1.0) || (1000000000.0 <= dVar42)) {
    return uVar19;
  }
  ppppppuStack_200 = ppppppuStack_1f8;
  pppppppuVar38 = &pppppppuStack_1e0;
  if ((bRam0000000003d700ae & 1) == 0) {
    func_0x010ec578(0x85cf);
    bRam0000000003d700ae = 1;
  }
  uVar18 = *(undefined8 *)(lVar17 + 0xf8);
  *(int *)(lVar17 + 0x100) = (int)dVar42;
  uVar21 = func_0x012e4c60(dVar42,1,0);
  auVar44._8_8_ = uVar18;
  auVar44._0_8_ = uVar21;
  if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
    func_0x010ec624(_DAT_03df6370);
  }
  lVar25 = func_0x014c38d0(_DAT_03e066a8,0);
  puVar39 = &UNK_011dc188;
  lVar17 = _DAT_03dc9bc0;
  goto code_r0x0217841c;
}



// EngineQuick$$FindMoM @ 0x14ea2f4  -- DECOMPILE FAILED

// EngineQuick$$PlayFixture @ 0x14ea6dc  -- DECOMPILE FAILED

