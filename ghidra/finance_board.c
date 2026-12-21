// ===== BoardScreen$$Awake @ 0x134e2a0 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__Awake(void)

{
  undefined4 uVar1;
  long lVar2;
  undefined8 uVar3;
  long lVar4;
  undefined8 extraout_x1;
  uint uVar5;
  long unaff_x19;
  undefined4 unaff_w20;
  long lVar6;
  char *unaff_x24;
  long *unaff_x25;
  long *unaff_x26;
  
  lVar2 = *unaff_x26;
  lVar6 = *(long *)(unaff_x19 + 0xb8);
  if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar2 = *unaff_x26;
  }
  uVar1 = func_0x02247178(*(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x210),unaff_w20,_DAT_03dac288);
  if (lVar6 == 0) {
code_r0x01350478:
    func_0x010ec648();
    goto code_r0x0135047c;
  }
  lVar2 = func_0x011609d8(lVar6,uVar1,*unaff_x24,0);
  if (*unaff_x24 != '\0') {
    if (*(long *)(unaff_x19 + 0xb8) == 0) goto code_r0x01350478;
    lVar2 = func_0x01160768(*(long *)(unaff_x19 + 0xb8),0);
  }
  uVar5 = 0;
  if (*unaff_x24 != '\0') {
    uVar5 = 0xffffffe9;
  }
  if (uVar5 != 0xffffffe9) {
    if ((uVar5 & 0xff) != 0) {
      return lVar2;
    }
    if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d8c458 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar2 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar2 == 0) || (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 == 0)) ||
       (lVar2 = func_0x0240d68c(lVar2,0), lVar2 == 0)) goto code_r0x0135047c;
    lVar2 = func_0x02bfa988(lVar2,0);
    lVar4 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar4 == 0) || (lVar4 = func_0x019fb4e4(lVar4,0), lVar4 == 0)) ||
       ((lVar4 = func_0x0240d68c(lVar4,0), lVar4 == 0 ||
        (lVar4 = func_0x02bfa988(lVar4,0), lVar4 == 0)))) goto code_r0x0135047c;
    uVar3 = func_0x02bf9eac(lVar4,0);
    lVar4 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar4 == 0) || (lVar4 = func_0x019fb4e4(lVar4,0), lVar4 == 0)) ||
       ((lVar4 = func_0x0240d68c(lVar4,0), lVar4 == 0 ||
        (lVar4 = func_0x02bfa988(lVar4,0), lVar4 == 0)))) goto code_r0x0135047c;
    func_0x02bf9eac(lVar4,0);
    func_0x02bfaf38(uVar3,0);
    if (lVar2 == 0) goto code_r0x0135047c;
    func_0x02bf9f5c(0,0,0,lVar2,0);
  }
  lVar2 = *unaff_x25;
  if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar2 = *unaff_x25;
  }
  if (*(long *)(*(long *)(lVar2 + 0xb8) + 8) != 0) {
    return lVar2;
  }
code_r0x0135047c:
  func_0x010ec648();
  func_0x010ec784(lVar6);
  uVar3 = func_0x010ec670();
  lVar2 = func_0x010ec614(uVar3,0);
  if ((bRam0000000003d7065d & 1) == 0) {
    func_0x010ec578(0xba6d);
    bRam0000000003d7065d = 1;
  }
  *(undefined1 *)(lVar2 + 0x254) = 0;
  if ((*(long *)(lVar2 + 0x210) != 0) &&
     (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
    func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x218),*(undefined4 *)(lVar2 + 0x21c),
                    *(undefined4 *)(lVar2 + 0x220),lVar6,0);
    if ((*(long *)(lVar2 + 0x210) != 0) &&
       (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
      func_0x02bfa8e0(*(undefined4 *)(lVar2 + 0x224),*(undefined4 *)(lVar2 + 0x228),
                      *(undefined4 *)(lVar2 + 0x22c),lVar6,0);
      if ((*(long *)(lVar2 + 0x210) != 0) &&
         (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
        func_0x02bfa090(*(undefined4 *)(lVar2 + 0x230),*(undefined4 *)(lVar2 + 0x234),
                        *(undefined4 *)(lVar2 + 0x238),lVar6,0);
        if ((*(long *)(lVar2 + 0x1f0) != 0) &&
           (lVar6 = func_0x02416858(*(long *)(lVar2 + 0x1f0),0), lVar6 != 0)) {
          func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x1f8),*(undefined4 *)(lVar2 + 0x1fc),
                          *(undefined4 *)(lVar2 + 0x200),lVar6,0);
          if ((*(long *)(lVar2 + 0x240) != 0) &&
             (lVar6 = func_0x02416858(*(long *)(lVar2 + 0x240),0), lVar6 != 0)) {
            func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x248),*(undefined4 *)(lVar2 + 0x24c),
                            *(undefined4 *)(lVar2 + 0x250),lVar6,0);
            if (*(long *)(lVar2 + 0x210) != 0) {
              func_0x02cbad00(*(long *)(lVar2 + 0x210),2,0);
              if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                 (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar6 != 0)) {
                func_0x02cbad00(lVar6,1,0);
                if ((*(long *)(lVar2 + 0x240) != 0) &&
                   (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30), lVar6 != 0)) {
                  func_0x02cbad00(lVar6,1,0);
                  if (*(long *)(lVar2 + 0x210) != 0) {
                    func_0x02cbaf30(0x3f800000,*(long *)(lVar2 + 0x210),0);
                    if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                       (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar6 != 0)
                       ) {
                      func_0x02cbaf30(0x3f800000,lVar6,0);
                      if ((*(long *)(lVar2 + 0x240) != 0) &&
                         (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30),
                         lVar6 != 0)) {
                        func_0x02cbaf30(0x3f800000,lVar6,0);
                        lVar6 = *(long *)(lVar2 + 0x210);
                        if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
                          func_0x010ec624();
                        }
                        lVar4 = func_0x0118d760(_DAT_03dcf698);
                        if ((lVar4 != 0) && (uVar3 = func_0x019fb4e4(lVar4,0), lVar6 != 0)) {
                          func_0x02cbb310(lVar6,uVar3,0);
                          if (*(long *)(lVar2 + 0x1f0) != 0) {
                            lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30);
                            lVar4 = func_0x0118d760(_DAT_03dcf698);
                            if ((lVar4 != 0) && (uVar3 = func_0x019fb4e4(lVar4,0), lVar6 != 0)) {
                              func_0x02cbb310(lVar6,uVar3,0);
                              if (*(long *)(lVar2 + 0x240) != 0) {
                                lVar2 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30);
                                lVar6 = func_0x0118d760(_DAT_03dcf698);
                                if ((lVar6 != 0) && (uVar3 = func_0x019fb4e4(lVar6,0), lVar2 != 0))
                                {
                                  func_0x02cbb310(lVar2,uVar3,0);
                                  lVar2 = func_0x0118d760(_DAT_03dcf698);
                                  if ((lVar2 != 0) && (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 != 0)
                                     ) {
                                    if (pcRam0000000003d7a978 == (code *)0x0) {
                                      pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360)
                                      ;
                                    }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                    lVar2 = (*pcRam0000000003d7a978)(lVar2,1);
                                    return lVar2;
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
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar2 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar2,0,0);
  if (lVar2 == 0) {
    lVar2 = func_0x010ec648();
    return lVar2;
  }
  *(undefined8 *)(lVar2 + 0x20) = extraout_x1;
  return lVar2;
}



// ===== BoardScreen$$InitBoard @ 0x134e968 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__InitBoard(void)

{
  undefined4 uVar1;
  long lVar2;
  undefined8 uVar3;
  long lVar4;
  long lVar5;
  undefined8 extraout_x1;
  uint uVar6;
  long unaff_x19;
  undefined4 unaff_w20;
  long unaff_x21;
  char *unaff_x24;
  long *unaff_x25;
  long *unaff_x26;
  
  func_0x010ec624();
  lVar2 = *(long *)(*(long *)(*unaff_x25 + 0xb8) + 8);
  if ((lVar2 != 0) && (func_0x014d55f8(lVar2,0), unaff_x21 != 0)) {
    func_0x014962d0();
    if (*(long *)(unaff_x19 + 0x30) != 0) {
      func_0x014962b4(*(long *)(unaff_x19 + 0x30),0);
      lVar2 = *unaff_x26;
      unaff_x21 = *(long *)(unaff_x19 + 0x58);
      if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
        func_0x010ec624();
        lVar2 = *unaff_x26;
      }
      uVar1 = func_0x02247178(*(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x1b0),unaff_w20,
                              _DAT_03dac288);
      if (unaff_x21 != 0) {
        lVar2 = func_0x011609d8(unaff_x21,uVar1,*unaff_x24,0);
        if (*unaff_x24 != '\0') {
          if (*(long *)(unaff_x19 + 0x58) == 0) goto code_r0x01350478;
          lVar2 = func_0x01160768(*(long *)(unaff_x19 + 0x58),0);
        }
        uVar6 = 0;
        if (*unaff_x24 != '\0') {
          uVar6 = 0xffffffe9;
        }
        if (uVar6 != 0xffffffe9) {
          if ((uVar6 & 0xff) != 0) {
            return lVar2;
          }
          if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          lVar2 = func_0x0118d760(_DAT_03dcf698);
          if (((lVar2 == 0) || (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 == 0)) ||
             (lVar2 = func_0x0240d68c(lVar2,0), lVar2 == 0)) goto code_r0x0135047c;
          lVar2 = func_0x02bfa988(lVar2,0);
          lVar4 = func_0x0118d760(_DAT_03dcf698);
          if (((lVar4 == 0) || (lVar4 = func_0x019fb4e4(lVar4,0), lVar4 == 0)) ||
             ((lVar4 = func_0x0240d68c(lVar4,0), lVar4 == 0 ||
              (lVar4 = func_0x02bfa988(lVar4,0), lVar4 == 0)))) goto code_r0x0135047c;
          uVar3 = func_0x02bf9eac(lVar4,0);
          lVar4 = func_0x0118d760(_DAT_03dcf698);
          if (((lVar4 == 0) || (lVar4 = func_0x019fb4e4(lVar4,0), lVar4 == 0)) ||
             ((lVar4 = func_0x0240d68c(lVar4,0), lVar4 == 0 ||
              (lVar4 = func_0x02bfa988(lVar4,0), lVar4 == 0)))) goto code_r0x0135047c;
          func_0x02bf9eac(lVar4,0);
          func_0x02bfaf38(uVar3,0);
          if (lVar2 == 0) goto code_r0x0135047c;
          func_0x02bf9f5c(0,0,0,lVar2,0);
        }
        lVar2 = *unaff_x25;
        if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
          func_0x010ec624();
          lVar2 = *unaff_x25;
        }
        if (*(long *)(*(long *)(lVar2 + 0xb8) + 8) != 0) {
          return lVar2;
        }
        goto code_r0x0135047c;
      }
    }
  }
code_r0x01350478:
  func_0x010ec648();
code_r0x0135047c:
  func_0x010ec648();
  func_0x010ec784(unaff_x21);
  uVar3 = func_0x010ec670();
  lVar2 = func_0x010ec614(uVar3,0);
  if ((bRam0000000003d7065d & 1) == 0) {
    func_0x010ec578(0xba6d);
    bRam0000000003d7065d = 1;
  }
  *(undefined1 *)(lVar2 + 0x254) = 0;
  if ((*(long *)(lVar2 + 0x210) != 0) &&
     (lVar4 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar4 != 0)) {
    func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x218),*(undefined4 *)(lVar2 + 0x21c),
                    *(undefined4 *)(lVar2 + 0x220),lVar4,0);
    if ((*(long *)(lVar2 + 0x210) != 0) &&
       (lVar4 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar4 != 0)) {
      func_0x02bfa8e0(*(undefined4 *)(lVar2 + 0x224),*(undefined4 *)(lVar2 + 0x228),
                      *(undefined4 *)(lVar2 + 0x22c),lVar4,0);
      if ((*(long *)(lVar2 + 0x210) != 0) &&
         (lVar4 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar4 != 0)) {
        func_0x02bfa090(*(undefined4 *)(lVar2 + 0x230),*(undefined4 *)(lVar2 + 0x234),
                        *(undefined4 *)(lVar2 + 0x238),lVar4,0);
        if ((*(long *)(lVar2 + 0x1f0) != 0) &&
           (lVar4 = func_0x02416858(*(long *)(lVar2 + 0x1f0),0), lVar4 != 0)) {
          func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x1f8),*(undefined4 *)(lVar2 + 0x1fc),
                          *(undefined4 *)(lVar2 + 0x200),lVar4,0);
          if ((*(long *)(lVar2 + 0x240) != 0) &&
             (lVar4 = func_0x02416858(*(long *)(lVar2 + 0x240),0), lVar4 != 0)) {
            func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x248),*(undefined4 *)(lVar2 + 0x24c),
                            *(undefined4 *)(lVar2 + 0x250),lVar4,0);
            if (*(long *)(lVar2 + 0x210) != 0) {
              func_0x02cbad00(*(long *)(lVar2 + 0x210),2,0);
              if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                 (lVar4 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar4 != 0)) {
                func_0x02cbad00(lVar4,1,0);
                if ((*(long *)(lVar2 + 0x240) != 0) &&
                   (lVar4 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30), lVar4 != 0)) {
                  func_0x02cbad00(lVar4,1,0);
                  if (*(long *)(lVar2 + 0x210) != 0) {
                    func_0x02cbaf30(0x3f800000,*(long *)(lVar2 + 0x210),0);
                    if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                       (lVar4 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar4 != 0)
                       ) {
                      func_0x02cbaf30(0x3f800000,lVar4,0);
                      if ((*(long *)(lVar2 + 0x240) != 0) &&
                         (lVar4 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30),
                         lVar4 != 0)) {
                        func_0x02cbaf30(0x3f800000,lVar4,0);
                        lVar4 = *(long *)(lVar2 + 0x210);
                        if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
                          func_0x010ec624();
                        }
                        lVar5 = func_0x0118d760(_DAT_03dcf698);
                        if ((lVar5 != 0) && (uVar3 = func_0x019fb4e4(lVar5,0), lVar4 != 0)) {
                          func_0x02cbb310(lVar4,uVar3,0);
                          if (*(long *)(lVar2 + 0x1f0) != 0) {
                            lVar4 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30);
                            lVar5 = func_0x0118d760(_DAT_03dcf698);
                            if ((lVar5 != 0) && (uVar3 = func_0x019fb4e4(lVar5,0), lVar4 != 0)) {
                              func_0x02cbb310(lVar4,uVar3,0);
                              if (*(long *)(lVar2 + 0x240) != 0) {
                                lVar2 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30);
                                lVar4 = func_0x0118d760(_DAT_03dcf698);
                                if ((lVar4 != 0) && (uVar3 = func_0x019fb4e4(lVar4,0), lVar2 != 0))
                                {
                                  func_0x02cbb310(lVar2,uVar3,0);
                                  lVar2 = func_0x0118d760(_DAT_03dcf698);
                                  if ((lVar2 != 0) && (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 != 0)
                                     ) {
                                    if (pcRam0000000003d7a978 == (code *)0x0) {
                                      pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360)
                                      ;
                                    }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                    lVar2 = (*pcRam0000000003d7a978)(lVar2,1);
                                    return lVar2;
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
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar2 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar2,0,0);
  if (lVar2 == 0) {
    lVar2 = func_0x010ec648();
    return lVar2;
  }
  *(undefined8 *)(lVar2 + 0x20) = extraout_x1;
  return lVar2;
}



// ===== BoardScreen$$InitJobVacancies @ 0x134ea14 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__InitJobVacancies(void)

{
  undefined4 uVar1;
  long lVar2;
  ulong uVar3;
  long *plVar4;
  undefined8 uVar5;
  long lVar6;
  long lVar7;
  undefined8 extraout_x1;
  uint uVar8;
  long unaff_x19;
  int unaff_w20;
  long unaff_x21;
  long *plVar9;
  char *unaff_x24;
  long *unaff_x25;
  long *unaff_x26;
  
  plVar9 = *(long **)(unaff_x21 + 0x290);
  lVar2 = *plVar9;
  if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar2 = *plVar9;
  }
  lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 8);
  if (lVar2 == 0) goto code_r0x0135047c;
  plVar9 = (long *)(ulong)*(uint *)(lVar2 + 0x18);
  if (((*(byte *)(*unaff_x26 + 0x12f) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar3 = func_0x012fe03c(plVar9,0);
  *(ulong *)(unaff_x19 + 0xd0) = uVar3;
  if (((uVar3 & 0xff) == 0) || ((uVar3 & 0xffffffff00000000) != 0x900000000)) {
    *unaff_x24 = '\x01';
  }
  if (unaff_w20 == 0x49) {
    lVar2 = *(long *)(unaff_x19 + 0x98);
    if ((((lVar2 == 0) || (lVar2 = func_0x0240d6cc(lVar2,0), lVar2 == 0)) ||
        (lVar2 = func_0x02416858(lVar2,0), lVar2 == 0)) ||
       (lVar2 = func_0x02bfbc50(lVar2,_DAT_03db8170,0), lVar2 == 0)) goto code_r0x0135047c;
    plVar4 = (long *)func_0x01823c68(lVar2,_DAT_03d91e78);
    lVar2 = *(long *)(unaff_x19 + 0x98);
    if (((lVar2 == 0) || (lVar2 = func_0x0240d6cc(lVar2,0), plVar9 = plVar4, lVar2 == 0)) ||
       ((lVar2 = func_0x02416858(lVar2,0), lVar2 == 0 ||
        ((lVar2 = func_0x02bfbc50(lVar2,_DAT_03db8170,0), lVar2 == 0 ||
         (uVar5 = func_0x0240d6cc(lVar2,0), plVar4 == (long *)0x0)))))) goto code_r0x0135047c;
    func_0x017d9a78(plVar4,uVar5,0,0);
  }
  else if (unaff_w20 == 0x4a) {
    if ((((*(long *)(unaff_x19 + 0x98) == 0) ||
         (lVar2 = func_0x0240d6cc(*(long *)(unaff_x19 + 0x98),0), lVar2 == 0)) ||
        (lVar2 = func_0x02416858(lVar2,0), lVar2 == 0)) ||
       ((lVar2 = func_0x02bfbc50(lVar2,_DAT_03d91d38,0), lVar2 == 0 ||
        (lVar2 = func_0x01823c68(lVar2,_DAT_03d9fb90), lVar2 == 0)))) goto code_r0x0135047c;
    func_0x0193f58c(lVar2,0);
  }
  else if (unaff_w20 == 0x4b) {
    if (((*(long *)(unaff_x19 + 0x98) == 0) ||
        (lVar2 = func_0x0240d6cc(*(long *)(unaff_x19 + 0x98),0), lVar2 == 0)) ||
       ((lVar2 = func_0x02416858(lVar2,0), lVar2 == 0 ||
        ((lVar2 = func_0x02bfbc50(lVar2,_DAT_03db0768,0), lVar2 == 0 ||
         (lVar2 = func_0x01823c68(lVar2,_DAT_03dd6778), lVar2 == 0)))))) goto code_r0x0135047c;
    func_0x01940ebc(lVar2,0);
  }
  lVar2 = *unaff_x26;
  plVar9 = *(long **)(unaff_x19 + 0x98);
  if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar2 = *unaff_x26;
  }
  uVar1 = func_0x02247178(*(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x1f0),unaff_w20,_DAT_03dac288);
  if (plVar9 == (long *)0x0) goto code_r0x0135047c;
  lVar2 = func_0x011609d8(plVar9,uVar1,*unaff_x24,0);
  if (*unaff_x24 != '\0') {
    lVar2 = *(long *)(unaff_x19 + 0x98);
    if (lVar2 == 0) goto code_r0x0135047c;
    lVar2 = func_0x01160768(lVar2,0);
  }
  uVar8 = 0;
  if (*unaff_x24 != '\0') {
    uVar8 = 0xffffffe9;
  }
  if (uVar8 != 0xffffffe9) {
    if ((uVar8 & 0xff) != 0) {
      return lVar2;
    }
    if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d8c458 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar2 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar2 == 0) || (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 == 0)) ||
       (lVar2 = func_0x0240d68c(lVar2,0), lVar2 == 0)) goto code_r0x0135047c;
    lVar2 = func_0x02bfa988(lVar2,0);
    lVar6 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar6 == 0) || (lVar6 = func_0x019fb4e4(lVar6,0), lVar6 == 0)) ||
       ((lVar6 = func_0x0240d68c(lVar6,0), lVar6 == 0 ||
        (lVar6 = func_0x02bfa988(lVar6,0), lVar6 == 0)))) goto code_r0x0135047c;
    uVar5 = func_0x02bf9eac(lVar6,0);
    lVar6 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar6 == 0) || (lVar6 = func_0x019fb4e4(lVar6,0), lVar6 == 0)) ||
       ((lVar6 = func_0x0240d68c(lVar6,0), lVar6 == 0 ||
        (lVar6 = func_0x02bfa988(lVar6,0), lVar6 == 0)))) goto code_r0x0135047c;
    func_0x02bf9eac(lVar6,0);
    func_0x02bfaf38(uVar5,0);
    if (lVar2 == 0) goto code_r0x0135047c;
    func_0x02bf9f5c(0,0,0,lVar2,0);
  }
  lVar2 = *unaff_x25;
  if (((*(byte *)(lVar2 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar2 = *unaff_x25;
  }
  if (*(long *)(*(long *)(lVar2 + 0xb8) + 8) != 0) {
    return lVar2;
  }
code_r0x0135047c:
  func_0x010ec648();
  func_0x010ec784(plVar9);
  uVar5 = func_0x010ec670();
  lVar2 = func_0x010ec614(uVar5,0);
  if ((bRam0000000003d7065d & 1) == 0) {
    func_0x010ec578(0xba6d);
    bRam0000000003d7065d = 1;
  }
  *(undefined1 *)(lVar2 + 0x254) = 0;
  if ((*(long *)(lVar2 + 0x210) != 0) &&
     (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
    func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x218),*(undefined4 *)(lVar2 + 0x21c),
                    *(undefined4 *)(lVar2 + 0x220),lVar6,0);
    if ((*(long *)(lVar2 + 0x210) != 0) &&
       (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
      func_0x02bfa8e0(*(undefined4 *)(lVar2 + 0x224),*(undefined4 *)(lVar2 + 0x228),
                      *(undefined4 *)(lVar2 + 0x22c),lVar6,0);
      if ((*(long *)(lVar2 + 0x210) != 0) &&
         (lVar6 = func_0x0240d68c(*(long *)(lVar2 + 0x210),0), lVar6 != 0)) {
        func_0x02bfa090(*(undefined4 *)(lVar2 + 0x230),*(undefined4 *)(lVar2 + 0x234),
                        *(undefined4 *)(lVar2 + 0x238),lVar6,0);
        if ((*(long *)(lVar2 + 0x1f0) != 0) &&
           (lVar6 = func_0x02416858(*(long *)(lVar2 + 0x1f0),0), lVar6 != 0)) {
          func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x1f8),*(undefined4 *)(lVar2 + 0x1fc),
                          *(undefined4 *)(lVar2 + 0x200),lVar6,0);
          if ((*(long *)(lVar2 + 0x240) != 0) &&
             (lVar6 = func_0x02416858(*(long *)(lVar2 + 0x240),0), lVar6 != 0)) {
            func_0x02bf9e04(*(undefined4 *)(lVar2 + 0x248),*(undefined4 *)(lVar2 + 0x24c),
                            *(undefined4 *)(lVar2 + 0x250),lVar6,0);
            if (*(long *)(lVar2 + 0x210) != 0) {
              func_0x02cbad00(*(long *)(lVar2 + 0x210),2,0);
              if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                 (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar6 != 0)) {
                func_0x02cbad00(lVar6,1,0);
                if ((*(long *)(lVar2 + 0x240) != 0) &&
                   (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30), lVar6 != 0)) {
                  func_0x02cbad00(lVar6,1,0);
                  if (*(long *)(lVar2 + 0x210) != 0) {
                    func_0x02cbaf30(0x3f800000,*(long *)(lVar2 + 0x210),0);
                    if ((*(long *)(lVar2 + 0x1f0) != 0) &&
                       (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30), lVar6 != 0)
                       ) {
                      func_0x02cbaf30(0x3f800000,lVar6,0);
                      if ((*(long *)(lVar2 + 0x240) != 0) &&
                         (lVar6 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30),
                         lVar6 != 0)) {
                        func_0x02cbaf30(0x3f800000,lVar6,0);
                        lVar6 = *(long *)(lVar2 + 0x210);
                        if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
                          func_0x010ec624();
                        }
                        lVar7 = func_0x0118d760(_DAT_03dcf698);
                        if ((lVar7 != 0) && (uVar5 = func_0x019fb4e4(lVar7,0), lVar6 != 0)) {
                          func_0x02cbb310(lVar6,uVar5,0);
                          if (*(long *)(lVar2 + 0x1f0) != 0) {
                            lVar6 = func_0x01824308(*(long *)(lVar2 + 0x1f0),_DAT_03d96d30);
                            lVar7 = func_0x0118d760(_DAT_03dcf698);
                            if ((lVar7 != 0) && (uVar5 = func_0x019fb4e4(lVar7,0), lVar6 != 0)) {
                              func_0x02cbb310(lVar6,uVar5,0);
                              if (*(long *)(lVar2 + 0x240) != 0) {
                                lVar2 = func_0x01824308(*(long *)(lVar2 + 0x240),_DAT_03d96d30);
                                lVar6 = func_0x0118d760(_DAT_03dcf698);
                                if ((lVar6 != 0) && (uVar5 = func_0x019fb4e4(lVar6,0), lVar2 != 0))
                                {
                                  func_0x02cbb310(lVar2,uVar5,0);
                                  lVar2 = func_0x0118d760(_DAT_03dcf698);
                                  if ((lVar2 != 0) && (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 != 0)
                                     ) {
                                    if (pcRam0000000003d7a978 == (code *)0x0) {
                                      pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360)
                                      ;
                                    }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                    lVar2 = (*pcRam0000000003d7a978)(lVar2,1);
                                    return lVar2;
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
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar2 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar2,0,0);
  if (lVar2 == 0) {
    lVar2 = func_0x010ec648();
    return lVar2;
  }
  *(undefined8 *)(lVar2 + 0x20) = extraout_x1;
  return lVar2;
}



// ===== BoardScreen$$InitTranslation @ 0x134f8d0 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__InitTranslation(void)

{
  long lVar1;
  long lVar2;
  long lVar3;
  undefined8 extraout_x1;
  uint uVar4;
  long unaff_x19;
  char *unaff_x24;
  long *unaff_x25;
  undefined8 uVar5;
  
  if (*(long *)(unaff_x19 + 0x1a8) == 0) {
    func_0x010ec648();
    goto code_r0x0135047c;
  }
  lVar1 = func_0x0151b2c8(*(long *)(unaff_x19 + 0x1a8),0,0);
  uVar4 = 0;
  if (*unaff_x24 != '\0') {
    uVar4 = 0xffffffe9;
  }
  if (uVar4 != 0xffffffe9) {
    if ((uVar4 & 0xff) != 0) {
      return lVar1;
    }
    if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d8c458 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar1 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar1 == 0) || (lVar1 = func_0x019fb4e4(lVar1,0), lVar1 == 0)) ||
       (lVar1 = func_0x0240d68c(lVar1,0), lVar1 == 0)) goto code_r0x0135047c;
    lVar1 = func_0x02bfa988(lVar1,0);
    lVar2 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar2 == 0) || (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 == 0)) ||
       ((lVar2 = func_0x0240d68c(lVar2,0), lVar2 == 0 ||
        (lVar2 = func_0x02bfa988(lVar2,0), lVar2 == 0)))) goto code_r0x0135047c;
    uVar5 = func_0x02bf9eac(lVar2,0);
    lVar2 = func_0x0118d760(_DAT_03dcf698);
    if (((lVar2 == 0) || (lVar2 = func_0x019fb4e4(lVar2,0), lVar2 == 0)) ||
       ((lVar2 = func_0x0240d68c(lVar2,0), lVar2 == 0 ||
        (lVar2 = func_0x02bfa988(lVar2,0), lVar2 == 0)))) goto code_r0x0135047c;
    func_0x02bf9eac(lVar2,0);
    func_0x02bfaf38(uVar5,0);
    if (lVar1 == 0) goto code_r0x0135047c;
    func_0x02bf9f5c(0,0,0,lVar1,0);
  }
  lVar1 = *unaff_x25;
  if (((*(byte *)(lVar1 + 0x12f) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xe0) == 0)) {
    func_0x010ec624();
    lVar1 = *unaff_x25;
  }
  if (*(long *)(*(long *)(lVar1 + 0xb8) + 8) != 0) {
    return lVar1;
  }
code_r0x0135047c:
  func_0x010ec648();
  func_0x010ec784();
  uVar5 = func_0x010ec670();
  lVar1 = func_0x010ec614(uVar5,0);
  if ((bRam0000000003d7065d & 1) == 0) {
    func_0x010ec578(0xba6d);
    bRam0000000003d7065d = 1;
  }
  *(undefined1 *)(lVar1 + 0x254) = 0;
  if ((*(long *)(lVar1 + 0x210) != 0) &&
     (lVar2 = func_0x0240d68c(*(long *)(lVar1 + 0x210),0), lVar2 != 0)) {
    func_0x02bf9e04(*(undefined4 *)(lVar1 + 0x218),*(undefined4 *)(lVar1 + 0x21c),
                    *(undefined4 *)(lVar1 + 0x220),lVar2,0);
    if ((*(long *)(lVar1 + 0x210) != 0) &&
       (lVar2 = func_0x0240d68c(*(long *)(lVar1 + 0x210),0), lVar2 != 0)) {
      func_0x02bfa8e0(*(undefined4 *)(lVar1 + 0x224),*(undefined4 *)(lVar1 + 0x228),
                      *(undefined4 *)(lVar1 + 0x22c),lVar2,0);
      if ((*(long *)(lVar1 + 0x210) != 0) &&
         (lVar2 = func_0x0240d68c(*(long *)(lVar1 + 0x210),0), lVar2 != 0)) {
        func_0x02bfa090(*(undefined4 *)(lVar1 + 0x230),*(undefined4 *)(lVar1 + 0x234),
                        *(undefined4 *)(lVar1 + 0x238),lVar2,0);
        if ((*(long *)(lVar1 + 0x1f0) != 0) &&
           (lVar2 = func_0x02416858(*(long *)(lVar1 + 0x1f0),0), lVar2 != 0)) {
          func_0x02bf9e04(*(undefined4 *)(lVar1 + 0x1f8),*(undefined4 *)(lVar1 + 0x1fc),
                          *(undefined4 *)(lVar1 + 0x200),lVar2,0);
          if ((*(long *)(lVar1 + 0x240) != 0) &&
             (lVar2 = func_0x02416858(*(long *)(lVar1 + 0x240),0), lVar2 != 0)) {
            func_0x02bf9e04(*(undefined4 *)(lVar1 + 0x248),*(undefined4 *)(lVar1 + 0x24c),
                            *(undefined4 *)(lVar1 + 0x250),lVar2,0);
            if (*(long *)(lVar1 + 0x210) != 0) {
              func_0x02cbad00(*(long *)(lVar1 + 0x210),2,0);
              if ((*(long *)(lVar1 + 0x1f0) != 0) &&
                 (lVar2 = func_0x01824308(*(long *)(lVar1 + 0x1f0),_DAT_03d96d30), lVar2 != 0)) {
                func_0x02cbad00(lVar2,1,0);
                if ((*(long *)(lVar1 + 0x240) != 0) &&
                   (lVar2 = func_0x01824308(*(long *)(lVar1 + 0x240),_DAT_03d96d30), lVar2 != 0)) {
                  func_0x02cbad00(lVar2,1,0);
                  if (*(long *)(lVar1 + 0x210) != 0) {
                    func_0x02cbaf30(0x3f800000,*(long *)(lVar1 + 0x210),0);
                    if ((*(long *)(lVar1 + 0x1f0) != 0) &&
                       (lVar2 = func_0x01824308(*(long *)(lVar1 + 0x1f0),_DAT_03d96d30), lVar2 != 0)
                       ) {
                      func_0x02cbaf30(0x3f800000,lVar2,0);
                      if ((*(long *)(lVar1 + 0x240) != 0) &&
                         (lVar2 = func_0x01824308(*(long *)(lVar1 + 0x240),_DAT_03d96d30),
                         lVar2 != 0)) {
                        func_0x02cbaf30(0x3f800000,lVar2,0);
                        lVar2 = *(long *)(lVar1 + 0x210);
                        if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
                          func_0x010ec624();
                        }
                        lVar3 = func_0x0118d760(_DAT_03dcf698);
                        if ((lVar3 != 0) && (uVar5 = func_0x019fb4e4(lVar3,0), lVar2 != 0)) {
                          func_0x02cbb310(lVar2,uVar5,0);
                          if (*(long *)(lVar1 + 0x1f0) != 0) {
                            lVar2 = func_0x01824308(*(long *)(lVar1 + 0x1f0),_DAT_03d96d30);
                            lVar3 = func_0x0118d760(_DAT_03dcf698);
                            if ((lVar3 != 0) && (uVar5 = func_0x019fb4e4(lVar3,0), lVar2 != 0)) {
                              func_0x02cbb310(lVar2,uVar5,0);
                              if (*(long *)(lVar1 + 0x240) != 0) {
                                lVar1 = func_0x01824308(*(long *)(lVar1 + 0x240),_DAT_03d96d30);
                                lVar2 = func_0x0118d760(_DAT_03dcf698);
                                if ((lVar2 != 0) && (uVar5 = func_0x019fb4e4(lVar2,0), lVar1 != 0))
                                {
                                  func_0x02cbb310(lVar1,uVar5,0);
                                  lVar1 = func_0x0118d760(_DAT_03dcf698);
                                  if ((lVar1 != 0) && (lVar1 = func_0x019fb4e4(lVar1,0), lVar1 != 0)
                                     ) {
                                    if (pcRam0000000003d7a978 == (code *)0x0) {
                                      pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360)
                                      ;
                                    }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                    lVar1 = (*pcRam0000000003d7a978)(lVar1,1);
                                    return lVar1;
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
              }
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar1 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar1,0,0);
  if (lVar1 == 0) {
    lVar1 = func_0x010ec648();
    return lVar1;
  }
  *(undefined8 *)(lVar1 + 0x20) = extraout_x1;
  return lVar1;
}



// ===== BoardScreen$$ChangeView @ 0x1350518 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__ChangeView(undefined8 param_1)

{
  long lVar1;
  long lVar2;
  undefined8 uVar3;
  undefined8 extraout_x1;
  long unaff_x19;
  
  func_0x02bfa8e0(param_1,0);
  if ((*(long *)(unaff_x19 + 0x210) != 0) &&
     (lVar1 = func_0x0240d68c(*(long *)(unaff_x19 + 0x210),0), lVar1 != 0)) {
    func_0x02bfa090(*(undefined4 *)(unaff_x19 + 0x230),*(undefined4 *)(unaff_x19 + 0x234),
                    *(undefined4 *)(unaff_x19 + 0x238),lVar1,0);
    if ((*(long *)(unaff_x19 + 0x1f0) != 0) &&
       (lVar1 = func_0x02416858(*(long *)(unaff_x19 + 0x1f0),0), lVar1 != 0)) {
      func_0x02bf9e04(*(undefined4 *)(unaff_x19 + 0x1f8),*(undefined4 *)(unaff_x19 + 0x1fc),
                      *(undefined4 *)(unaff_x19 + 0x200),lVar1,0);
      if ((*(long *)(unaff_x19 + 0x240) != 0) &&
         (lVar1 = func_0x02416858(*(long *)(unaff_x19 + 0x240),0), lVar1 != 0)) {
        func_0x02bf9e04(*(undefined4 *)(unaff_x19 + 0x248),*(undefined4 *)(unaff_x19 + 0x24c),
                        *(undefined4 *)(unaff_x19 + 0x250),lVar1,0);
        if (*(long *)(unaff_x19 + 0x210) != 0) {
          func_0x02cbad00(*(long *)(unaff_x19 + 0x210),2,0);
          if (*(long *)(unaff_x19 + 0x1f0) != 0) {
            lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30);
            if (lVar1 != 0) {
              func_0x02cbad00(lVar1,1,0);
              if ((*(long *)(unaff_x19 + 0x240) != 0) &&
                 (lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30), lVar1 != 0))
              {
                func_0x02cbad00(lVar1,1,0);
                if (*(long *)(unaff_x19 + 0x210) != 0) {
                  func_0x02cbaf30(0x3f800000,*(long *)(unaff_x19 + 0x210),0);
                  if ((*(long *)(unaff_x19 + 0x1f0) != 0) &&
                     (lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30),
                     lVar1 != 0)) {
                    func_0x02cbaf30(0x3f800000,lVar1,0);
                    if ((*(long *)(unaff_x19 + 0x240) != 0) &&
                       (lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30),
                       lVar1 != 0)) {
                      func_0x02cbaf30(0x3f800000,lVar1,0);
                      lVar1 = *(long *)(unaff_x19 + 0x210);
                      if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) &&
                         (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
                        func_0x010ec624();
                      }
                      lVar2 = func_0x0118d760(_DAT_03dcf698);
                      if ((lVar2 != 0) && (uVar3 = func_0x019fb4e4(lVar2,0), lVar1 != 0)) {
                        func_0x02cbb310(lVar1,uVar3,0);
                        if (*(long *)(unaff_x19 + 0x1f0) != 0) {
                          lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30);
                          lVar2 = func_0x0118d760(_DAT_03dcf698);
                          if ((lVar2 != 0) && (uVar3 = func_0x019fb4e4(lVar2,0), lVar1 != 0)) {
                            func_0x02cbb310(lVar1,uVar3,0);
                            if (*(long *)(unaff_x19 + 0x240) != 0) {
                              lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30);
                              lVar2 = func_0x0118d760(_DAT_03dcf698);
                              if ((lVar2 != 0) && (uVar3 = func_0x019fb4e4(lVar2,0), lVar1 != 0)) {
                                func_0x02cbb310(lVar1,uVar3,0);
                                lVar1 = func_0x0118d760(_DAT_03dcf698);
                                if ((lVar1 != 0) && (lVar1 = func_0x019fb4e4(lVar1,0), lVar1 != 0))
                                {
                                  if (pcRam0000000003d7a978 == (code *)0x0) {
                                    pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360);
                                  }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                                  lVar1 = (*pcRam0000000003d7a978)(lVar1,1);
                                  return lVar1;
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
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar1 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar1,0,0);
  if (lVar1 == 0) {
    lVar1 = func_0x010ec648();
    return lVar1;
  }
  *(undefined8 *)(lVar1 + 0x20) = extraout_x1;
  return lVar1;
}



// ===== BoardScreen$$ClearJobVacancies @ 0x1350690 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__ClearJobVacancies(void)

{
  long lVar1;
  long lVar2;
  undefined8 uVar3;
  undefined8 extraout_x1;
  long unaff_x19;
  undefined8 *unaff_x21;
  undefined8 *unaff_x22;
  
  func_0x02cbb310();
  if (*(long *)(unaff_x19 + 0x1f0) != 0) {
    lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),*unaff_x21);
    lVar2 = func_0x0118d760(*unaff_x22);
    if ((lVar2 != 0) && (uVar3 = func_0x019fb4e4(lVar2,0), lVar1 != 0)) {
      func_0x02cbb310(lVar1,uVar3,0);
      if (*(long *)(unaff_x19 + 0x240) != 0) {
        lVar1 = func_0x01824308(*(long *)(unaff_x19 + 0x240),*unaff_x21);
        lVar2 = func_0x0118d760(*unaff_x22);
        if ((lVar2 != 0) && (uVar3 = func_0x019fb4e4(lVar2,0), lVar1 != 0)) {
          func_0x02cbb310(lVar1,uVar3,0);
          lVar1 = func_0x0118d760(*unaff_x22);
          if ((lVar1 != 0) && (lVar1 = func_0x019fb4e4(lVar1,0), lVar1 != 0)) {
            if (pcRam0000000003d7a978 == (code *)0x0) {
              pcRam0000000003d7a978 = (code *)func_0x010ec52c(&UNK_02fa6360);
            }
                    /* WARNING: Could not recover jumptable at 0x024096d4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
            lVar1 = (*pcRam0000000003d7a978)(lVar1,1);
            return lVar1;
          }
        }
      }
    }
  }
  func_0x010ec648();
  if ((bRam0000000003d7065e & 1) == 0) {
    func_0x010ec578(0xba80);
    bRam0000000003d7065e = 1;
  }
  lVar1 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar1,0,0);
  if (lVar1 == 0) {
    lVar1 = func_0x010ec648();
    return lVar1;
  }
  *(undefined8 *)(lVar1 + 0x20) = extraout_x1;
  return lVar1;
}



// ===== BoardScreen$$InitFanConfidence @ 0x1350780 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__InitFanConfidence(void)

{
  long lVar1;
  undefined1 in_w8;
  undefined8 unaff_x19;
  long unaff_x20;
  
  *(undefined1 *)(unaff_x20 + 0x65e) = in_w8;
  lVar1 = func_0x010ec640(_DAT_03d8c5a8);
  func_0x019538b4(lVar1,0,0);
  if (lVar1 == 0) {
    lVar1 = func_0x010ec648();
    return lVar1;
  }
  *(undefined8 *)(lVar1 + 0x20) = unaff_x19;
  return lVar1;
}



// ===== BoardScreen$$InitBoardConfidence @ 0x1350878 =====

/* WARNING: Possible PIC construction at 0x0126b7e4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126ba04: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126bb0c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126bd00: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126be08: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126bf90: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0126c3c0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01252bdc: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012530a4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0125332c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x02413910: Changing call to branch */
/* WARNING: Possible PIC construction at 0x02413980: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01253518: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01253894: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0125395c: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01253cb0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012542c0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012545d8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012546a8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012547c4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012548e4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01254cac: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01254f94: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01255048: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012551d4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x012553c0: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0124e1c4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x0124e3d4: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01255738: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01255914: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01253e40: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01252da8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01252eac: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x01252dac) */
/* WARNING: Removing unreachable block (ram,0x01252dbc) */
/* WARNING: Removing unreachable block (ram,0x01252dd4) */
/* WARNING: Removing unreachable block (ram,0x01252df4) */
/* WARNING: Removing unreachable block (ram,0x01252dfc) */
/* WARNING: Removing unreachable block (ram,0x01252e04) */
/* WARNING: Removing unreachable block (ram,0x01252e1c) */
/* WARNING: Removing unreachable block (ram,0x01252e28) */
/* WARNING: Removing unreachable block (ram,0x01252e50) */
/* WARNING: Removing unreachable block (ram,0x01252e68) */
/* WARNING: Removing unreachable block (ram,0x01252e74) */
/* WARNING: Removing unreachable block (ram,0x01252ea0) */
/* WARNING: Removing unreachable block (ram,0x01253e44) */
/* WARNING: Removing unreachable block (ram,0x01253e54) */
/* WARNING: Removing unreachable block (ram,0x01253e6c) */
/* WARNING: Removing unreachable block (ram,0x01253ecc) */
/* WARNING: Removing unreachable block (ram,0x01253e8c) */
/* WARNING: Removing unreachable block (ram,0x01253ea0) */
/* WARNING: Removing unreachable block (ram,0x01253ea8) */
/* WARNING: Removing unreachable block (ram,0x01253eac) */
/* WARNING: Removing unreachable block (ram,0x01253ed0) */
/* WARNING: Removing unreachable block (ram,0x01253ee0) */
/* WARNING: Removing unreachable block (ram,0x01253f08) */
/* WARNING: Removing unreachable block (ram,0x01253f20) */
/* WARNING: Removing unreachable block (ram,0x01253f2c) */
/* WARNING: Removing unreachable block (ram,0x01253f58) */
/* WARNING: Removing unreachable block (ram,0x01253ec8) */
/* WARNING: Removing unreachable block (ram,0x01255918) */
/* WARNING: Removing unreachable block (ram,0x0125591c) */
/* WARNING: Removing unreachable block (ram,0x0125592c) */
/* WARNING: Removing unreachable block (ram,0x01255944) */
/* WARNING: Removing unreachable block (ram,0x0125595c) */
/* WARNING: Removing unreachable block (ram,0x01255978) */
/* WARNING: Removing unreachable block (ram,0x01255980) */
/* WARNING: Removing unreachable block (ram,0x01255988) */
/* WARNING: Removing unreachable block (ram,0x01255994) */
/* WARNING: Removing unreachable block (ram,0x0125599c) */
/* WARNING: Removing unreachable block (ram,0x012559a4) */
/* WARNING: Removing unreachable block (ram,0x012559b0) */
/* WARNING: Removing unreachable block (ram,0x012559ec) */
/* WARNING: Removing unreachable block (ram,0x01255a04) */
/* WARNING: Removing unreachable block (ram,0x01255a1c) */
/* WARNING: Removing unreachable block (ram,0x01255a3c) */
/* WARNING: Removing unreachable block (ram,0x01255a54) */
/* WARNING: Removing unreachable block (ram,0x01255a74) */
/* WARNING: Removing unreachable block (ram,0x01255a7c) */
/* WARNING: Removing unreachable block (ram,0x01255a84) */
/* WARNING: Removing unreachable block (ram,0x01255a9c) */
/* WARNING: Removing unreachable block (ram,0x01255ac4) */
/* WARNING: Removing unreachable block (ram,0x01255adc) */
/* WARNING: Removing unreachable block (ram,0x01255b04) */
/* WARNING: Removing unreachable block (ram,0x01255b10) */
/* WARNING: Removing unreachable block (ram,0x01255b38) */
/* WARNING: Removing unreachable block (ram,0x01255b50) */
/* WARNING: Removing unreachable block (ram,0x01255b64) */
/* WARNING: Removing unreachable block (ram,0x01255b98) */
/* WARNING: Removing unreachable block (ram,0x0125573c) */
/* WARNING: Removing unreachable block (ram,0x01255740) */
/* WARNING: Removing unreachable block (ram,0x0125575c) */
/* WARNING: Removing unreachable block (ram,0x01255764) */
/* WARNING: Removing unreachable block (ram,0x0125576c) */
/* WARNING: Removing unreachable block (ram,0x01255784) */
/* WARNING: Removing unreachable block (ram,0x012557ac) */
/* WARNING: Removing unreachable block (ram,0x012557b4) */
/* WARNING: Removing unreachable block (ram,0x012557cc) */
/* WARNING: Removing unreachable block (ram,0x01255800) */
/* WARNING: Removing unreachable block (ram,0x0124e1c8) */
/* WARNING: Removing unreachable block (ram,0x0124e1dc) */
/* WARNING: Removing unreachable block (ram,0x0124e1ec) */
/* WARNING: Removing unreachable block (ram,0x0124e210) */
/* WARNING: Removing unreachable block (ram,0x0124e220) */
/* WARNING: Removing unreachable block (ram,0x0124e230) */
/* WARNING: Removing unreachable block (ram,0x0124e250) */
/* WARNING: Removing unreachable block (ram,0x0124e258) */
/* WARNING: Removing unreachable block (ram,0x0124e260) */
/* WARNING: Removing unreachable block (ram,0x0124e274) */
/* WARNING: Removing unreachable block (ram,0x0124e278) */
/* WARNING: Removing unreachable block (ram,0x0124e288) */
/* WARNING: Removing unreachable block (ram,0x0124e298) */
/* WARNING: Removing unreachable block (ram,0x0124e2b4) */
/* WARNING: Removing unreachable block (ram,0x0124e2cc) */
/* WARNING: Removing unreachable block (ram,0x0124e2dc) */
/* WARNING: Removing unreachable block (ram,0x0124e300) */
/* WARNING: Removing unreachable block (ram,0x0124e308) */
/* WARNING: Removing unreachable block (ram,0x0124e310) */
/* WARNING: Removing unreachable block (ram,0x0124e3d8) */
/* WARNING: Removing unreachable block (ram,0x0124e3e0) */
/* WARNING: Removing unreachable block (ram,0x0124e40c) */
/* WARNING: Removing unreachable block (ram,0x0124e42c) */
/* WARNING: Removing unreachable block (ram,0x0124e434) */
/* WARNING: Removing unreachable block (ram,0x0124e438) */
/* WARNING: Removing unreachable block (ram,0x0124e444) */
/* WARNING: Removing unreachable block (ram,0x0124e44c) */
/* WARNING: Removing unreachable block (ram,0x0124e470) */
/* WARNING: Removing unreachable block (ram,0x0124e478) */
/* WARNING: Removing unreachable block (ram,0x0124e480) */
/* WARNING: Removing unreachable block (ram,0x0124e48c) */
/* WARNING: Removing unreachable block (ram,0x0124e4a0) */
/* WARNING: Removing unreachable block (ram,0x0124e4bc) */
/* WARNING: Removing unreachable block (ram,0x0124e4dc) */
/* WARNING: Removing unreachable block (ram,0x0124e508) */
/* WARNING: Removing unreachable block (ram,0x0124e51c) */
/* WARNING: Removing unreachable block (ram,0x0124e538) */
/* WARNING: Removing unreachable block (ram,0x0124e55c) */
/* WARNING: Removing unreachable block (ram,0x0124e56c) */
/* WARNING: Removing unreachable block (ram,0x0124e324) */
/* WARNING: Removing unreachable block (ram,0x0124e334) */
/* WARNING: Removing unreachable block (ram,0x0124e344) */
/* WARNING: Removing unreachable block (ram,0x0124e358) */
/* WARNING: Removing unreachable block (ram,0x0124e360) */
/* WARNING: Removing unreachable block (ram,0x0124e378) */
/* WARNING: Removing unreachable block (ram,0x0124e388) */
/* WARNING: Removing unreachable block (ram,0x0124e394) */
/* WARNING: Removing unreachable block (ram,0x0124e3c8) */
/* WARNING: Removing unreachable block (ram,0x012553c4) */
/* WARNING: Removing unreachable block (ram,0x012553c8) */
/* WARNING: Removing unreachable block (ram,0x012553f4) */
/* WARNING: Removing unreachable block (ram,0x0125541c) */
/* WARNING: Removing unreachable block (ram,0x01255424) */
/* WARNING: Removing unreachable block (ram,0x0125543c) */
/* WARNING: Removing unreachable block (ram,0x01255468) */
/* WARNING: Removing unreachable block (ram,0x012551d8) */
/* WARNING: Removing unreachable block (ram,0x012551f0) */
/* WARNING: Removing unreachable block (ram,0x012551f8) */
/* WARNING: Removing unreachable block (ram,0x01255200) */
/* WARNING: Removing unreachable block (ram,0x0125548c) */
/* WARNING: Removing unreachable block (ram,0x01255214) */
/* WARNING: Removing unreachable block (ram,0x01255220) */
/* WARNING: Removing unreachable block (ram,0x01255228) */
/* WARNING: Removing unreachable block (ram,0x0125522c) */
/* WARNING: Removing unreachable block (ram,0x0125523c) */
/* WARNING: Removing unreachable block (ram,0x01255250) */
/* WARNING: Removing unreachable block (ram,0x01255268) */
/* WARNING: Removing unreachable block (ram,0x0125527c) */
/* WARNING: Removing unreachable block (ram,0x012552a0) */
/* WARNING: Removing unreachable block (ram,0x012552b8) */
/* WARNING: Removing unreachable block (ram,0x012552d4) */
/* WARNING: Removing unreachable block (ram,0x012552ec) */
/* WARNING: Removing unreachable block (ram,0x012552f8) */
/* WARNING: Removing unreachable block (ram,0x01255330) */
/* WARNING: Removing unreachable block (ram,0x01255360) */
/* WARNING: Removing unreachable block (ram,0x01255368) */
/* WARNING: Removing unreachable block (ram,0x01255380) */
/* WARNING: Removing unreachable block (ram,0x012554a4) */
/* WARNING: Removing unreachable block (ram,0x012554c0) */
/* WARNING: Removing unreachable block (ram,0x012554f0) */
/* WARNING: Removing unreachable block (ram,0x01255508) */
/* WARNING: Removing unreachable block (ram,0x01255510) */
/* WARNING: Removing unreachable block (ram,0x0125551c) */
/* WARNING: Removing unreachable block (ram,0x01255534) */
/* WARNING: Removing unreachable block (ram,0x0125555c) */
/* WARNING: Removing unreachable block (ram,0x01255564) */
/* WARNING: Removing unreachable block (ram,0x0125556c) */
/* WARNING: Removing unreachable block (ram,0x01255584) */
/* WARNING: Removing unreachable block (ram,0x012555a4) */
/* WARNING: Removing unreachable block (ram,0x012555b0) */
/* WARNING: Removing unreachable block (ram,0x012555c8) */
/* WARNING: Removing unreachable block (ram,0x012555d8) */
/* WARNING: Removing unreachable block (ram,0x012555ec) */
/* WARNING: Removing unreachable block (ram,0x01255604) */
/* WARNING: Removing unreachable block (ram,0x01255610) */
/* WARNING: Removing unreachable block (ram,0x01255648) */
/* WARNING: Removing unreachable block (ram,0x01255678) */
/* WARNING: Removing unreachable block (ram,0x01255680) */
/* WARNING: Removing unreachable block (ram,0x01255698) */
/* WARNING: Removing unreachable block (ram,0x012556b4) */
/* WARNING: Removing unreachable block (ram,0x012556bc) */
/* WARNING: Removing unreachable block (ram,0x012556c4) */
/* WARNING: Removing unreachable block (ram,0x012556d0) */
/* WARNING: Removing unreachable block (ram,0x012556d8) */
/* WARNING: Removing unreachable block (ram,0x012556e0) */
/* WARNING: Removing unreachable block (ram,0x012556ec) */
/* WARNING: Removing unreachable block (ram,0x01255728) */
/* WARNING: Removing unreachable block (ram,0x01255828) */
/* WARNING: Removing unreachable block (ram,0x01255854) */
/* WARNING: Removing unreachable block (ram,0x0125586c) */
/* WARNING: Removing unreachable block (ram,0x0125588c) */
/* WARNING: Removing unreachable block (ram,0x01255bbc) */
/* WARNING: Removing unreachable block (ram,0x01255bc0) */
/* WARNING: Removing unreachable block (ram,0x01255be4) */
/* WARNING: Removing unreachable block (ram,0x01255bfc) */
/* WARNING: Removing unreachable block (ram,0x01255c0c) */
/* WARNING: Removing unreachable block (ram,0x01255c1c) */
/* WARNING: Removing unreachable block (ram,0x01255c80) */
/* WARNING: Removing unreachable block (ram,0x01255ca0) */
/* WARNING: Removing unreachable block (ram,0x01255cb8) */
/* WARNING: Removing unreachable block (ram,0x01255cec) */
/* WARNING: Removing unreachable block (ram,0x01255cf4) */
/* WARNING: Removing unreachable block (ram,0x01255cfc) */
/* WARNING: Removing unreachable block (ram,0x01255d34) */
/* WARNING: Removing unreachable block (ram,0x01255d50) */
/* WARNING: Removing unreachable block (ram,0x01255d68) */
/* WARNING: Removing unreachable block (ram,0x01255d14) */
/* WARNING: Removing unreachable block (ram,0x01255c20) */
/* WARNING: Removing unreachable block (ram,0x01255c78) */
/* WARNING: Removing unreachable block (ram,0x01255c2c) */
/* WARNING: Removing unreachable block (ram,0x01255c40) */
/* WARNING: Removing unreachable block (ram,0x01255c48) */
/* WARNING: Removing unreachable block (ram,0x01255c4c) */
/* WARNING: Removing unreachable block (ram,0x01255c6c) */
/* WARNING: Removing unreachable block (ram,0x012558a8) */
/* WARNING: Removing unreachable block (ram,0x012558e4) */
/* WARNING: Removing unreachable block (ram,0x012558ec) */
/* WARNING: Removing unreachable block (ram,0x012558f4) */
/* WARNING: Removing unreachable block (ram,0x0125572c) */
/* WARNING: Removing unreachable block (ram,0x012554b8) */
/* WARNING: Removing unreachable block (ram,0x0124dfc8) */
/* WARNING: Removing unreachable block (ram,0x0124dfe8) */
/* WARNING: Removing unreachable block (ram,0x0124e000) */
/* WARNING: Removing unreachable block (ram,0x0124e008) */
/* WARNING: Removing unreachable block (ram,0x0124e014) */
/* WARNING: Removing unreachable block (ram,0x0124e01c) */
/* WARNING: Removing unreachable block (ram,0x0124e038) */
/* WARNING: Removing unreachable block (ram,0x0124e0f0) */
/* WARNING: Removing unreachable block (ram,0x0124e048) */
/* WARNING: Removing unreachable block (ram,0x0124e02c) */
/* WARNING: Removing unreachable block (ram,0x0124e054) */
/* WARNING: Removing unreachable block (ram,0x0124e08c) */
/* WARNING: Removing unreachable block (ram,0x0124e094) */
/* WARNING: Removing unreachable block (ram,0x0124e098) */
/* WARNING: Removing unreachable block (ram,0x0124e0b4) */
/* WARNING: Removing unreachable block (ram,0x0124e0c4) */
/* WARNING: Removing unreachable block (ram,0x0124e0cc) */
/* WARNING: Removing unreachable block (ram,0x0124e0d0) */
/* WARNING: Removing unreachable block (ram,0x0124e0e0) */
/* WARNING: Removing unreachable block (ram,0x012553b4) */
/* WARNING: Removing unreachable block (ram,0x0125504c) */
/* WARNING: Removing unreachable block (ram,0x01255050) */
/* WARNING: Removing unreachable block (ram,0x0125507c) */
/* WARNING: Removing unreachable block (ram,0x012550a4) */
/* WARNING: Removing unreachable block (ram,0x012550ac) */
/* WARNING: Removing unreachable block (ram,0x012550c4) */
/* WARNING: Removing unreachable block (ram,0x012550f0) */
/* WARNING: Removing unreachable block (ram,0x01254f98) */
/* WARNING: Removing unreachable block (ram,0x01254f9c) */
/* WARNING: Removing unreachable block (ram,0x01254fc8) */
/* WARNING: Removing unreachable block (ram,0x01254ff0) */
/* WARNING: Removing unreachable block (ram,0x01254ff8) */
/* WARNING: Removing unreachable block (ram,0x01255010) */
/* WARNING: Removing unreachable block (ram,0x0125503c) */
/* WARNING: Removing unreachable block (ram,0x01254cb0) */
/* WARNING: Removing unreachable block (ram,0x012548e8) */
/* WARNING: Removing unreachable block (ram,0x01254900) */
/* WARNING: Removing unreachable block (ram,0x01254908) */
/* WARNING: Removing unreachable block (ram,0x01254910) */
/* WARNING: Removing unreachable block (ram,0x01254924) */
/* WARNING: Removing unreachable block (ram,0x01254964) */
/* WARNING: Removing unreachable block (ram,0x01254988) */
/* WARNING: Removing unreachable block (ram,0x012549a0) */
/* WARNING: Removing unreachable block (ram,0x012549b0) */
/* WARNING: Removing unreachable block (ram,0x012549d4) */
/* WARNING: Removing unreachable block (ram,0x01254a10) */
/* WARNING: Removing unreachable block (ram,0x012549e4) */
/* WARNING: Removing unreachable block (ram,0x01254a3c) */
/* WARNING: Removing unreachable block (ram,0x012549ec) */
/* WARNING: Removing unreachable block (ram,0x01254a40) */
/* WARNING: Removing unreachable block (ram,0x01254a44) */
/* WARNING: Removing unreachable block (ram,0x01254a58) */
/* WARNING: Removing unreachable block (ram,0x01254a60) */
/* WARNING: Removing unreachable block (ram,0x01254a84) */
/* WARNING: Removing unreachable block (ram,0x01254a90) */
/* WARNING: Removing unreachable block (ram,0x01254ab8) */
/* WARNING: Removing unreachable block (ram,0x01254ad0) */
/* WARNING: Removing unreachable block (ram,0x01254ae0) */
/* WARNING: Removing unreachable block (ram,0x01254b0c) */
/* WARNING: Removing unreachable block (ram,0x01254b74) */
/* WARNING: Removing unreachable block (ram,0x01254b1c) */
/* WARNING: Removing unreachable block (ram,0x01254b2c) */
/* WARNING: Removing unreachable block (ram,0x01254b34) */
/* WARNING: Removing unreachable block (ram,0x01254b38) */
/* WARNING: Removing unreachable block (ram,0x01254b4c) */
/* WARNING: Removing unreachable block (ram,0x01254ba4) */
/* WARNING: Removing unreachable block (ram,0x01254ba8) */
/* WARNING: Removing unreachable block (ram,0x01254bc0) */
/* WARNING: Removing unreachable block (ram,0x01254bc8) */
/* WARNING: Removing unreachable block (ram,0x01254bec) */
/* WARNING: Removing unreachable block (ram,0x01254bf8) */
/* WARNING: Removing unreachable block (ram,0x01254c24) */
/* WARNING: Removing unreachable block (ram,0x01254c3c) */
/* WARNING: Removing unreachable block (ram,0x01254c74) */
/* WARNING: Removing unreachable block (ram,0x01254c7c) */
/* WARNING: Removing unreachable block (ram,0x01254c84) */
/* WARNING: Removing unreachable block (ram,0x01254cbc) */
/* WARNING: Removing unreachable block (ram,0x01254cc0) */
/* WARNING: Removing unreachable block (ram,0x01254ccc) */
/* WARNING: Removing unreachable block (ram,0x01254cd4) */
/* WARNING: Removing unreachable block (ram,0x01254cd8) */
/* WARNING: Removing unreachable block (ram,0x01255114) */
/* WARNING: Removing unreachable block (ram,0x01254cec) */
/* WARNING: Removing unreachable block (ram,0x01254d04) */
/* WARNING: Removing unreachable block (ram,0x01254d20) */
/* WARNING: Removing unreachable block (ram,0x01254d28) */
/* WARNING: Removing unreachable block (ram,0x01254d2c) */
/* WARNING: Removing unreachable block (ram,0x01254d70) */
/* WARNING: Removing unreachable block (ram,0x01254dc8) */
/* WARNING: Removing unreachable block (ram,0x01254ddc) */
/* WARNING: Removing unreachable block (ram,0x01254df4) */
/* WARNING: Removing unreachable block (ram,0x01254e08) */
/* WARNING: Removing unreachable block (ram,0x01254e24) */
/* WARNING: Removing unreachable block (ram,0x01254e30) */
/* WARNING: Removing unreachable block (ram,0x01254e48) */
/* WARNING: Removing unreachable block (ram,0x01254e58) */
/* WARNING: Removing unreachable block (ram,0x01254e6c) */
/* WARNING: Removing unreachable block (ram,0x01254e84) */
/* WARNING: Removing unreachable block (ram,0x01254e94) */
/* WARNING: Removing unreachable block (ram,0x01254ea8) */
/* WARNING: Removing unreachable block (ram,0x01254ec0) */
/* WARNING: Removing unreachable block (ram,0x01254ecc) */
/* WARNING: Removing unreachable block (ram,0x01254f04) */
/* WARNING: Removing unreachable block (ram,0x01254f34) */
/* WARNING: Removing unreachable block (ram,0x01254f3c) */
/* WARNING: Removing unreachable block (ram,0x01254f54) */
/* WARNING: Removing unreachable block (ram,0x0125512c) */
/* WARNING: Removing unreachable block (ram,0x01255158) */
/* WARNING: Removing unreachable block (ram,0x01255170) */
/* WARNING: Removing unreachable block (ram,0x012551a4) */
/* WARNING: Removing unreachable block (ram,0x012551ac) */
/* WARNING: Removing unreachable block (ram,0x012551b4) */
/* WARNING: Removing unreachable block (ram,0x01254f88) */
/* WARNING: Removing unreachable block (ram,0x01254c98) */
/* WARNING: Removing unreachable block (ram,0x01254b50) */
/* WARNING: Removing unreachable block (ram,0x01254b6c) */
/* WARNING: Removing unreachable block (ram,0x01254b78) */
/* WARNING: Removing unreachable block (ram,0x01254b8c) */
/* WARNING: Removing unreachable block (ram,0x012549f8) */
/* WARNING: Removing unreachable block (ram,0x01254a08) */
/* WARNING: Removing unreachable block (ram,0x01254a14) */
/* WARNING: Removing unreachable block (ram,0x01254a28) */
/* WARNING: Removing unreachable block (ram,0x0125494c) */
/* WARNING: Removing unreachable block (ram,0x01254958) */
/* WARNING: Removing unreachable block (ram,0x012547c8) */
/* WARNING: Removing unreachable block (ram,0x012547e0) */
/* WARNING: Removing unreachable block (ram,0x012547e8) */
/* WARNING: Removing unreachable block (ram,0x012547f0) */
/* WARNING: Removing unreachable block (ram,0x01254804) */
/* WARNING: Removing unreachable block (ram,0x0125482c) */
/* WARNING: Removing unreachable block (ram,0x01254838) */
/* WARNING: Removing unreachable block (ram,0x012546ac) */
/* WARNING: Removing unreachable block (ram,0x012546b0) */
/* WARNING: Removing unreachable block (ram,0x012546bc) */
/* WARNING: Removing unreachable block (ram,0x012546d4) */
/* WARNING: Removing unreachable block (ram,0x012546e8) */
/* WARNING: Removing unreachable block (ram,0x012542c4) */
/* WARNING: Removing unreachable block (ram,0x01253cb4) */
/* WARNING: Removing unreachable block (ram,0x01253cb8) */
/* WARNING: Removing unreachable block (ram,0x01253cc8) */
/* WARNING: Removing unreachable block (ram,0x01253ce0) */
/* WARNING: Removing unreachable block (ram,0x01253cf4) */
/* WARNING: Removing unreachable block (ram,0x01253d18) */
/* WARNING: Removing unreachable block (ram,0x01253d30) */
/* WARNING: Removing unreachable block (ram,0x01253d98) */
/* WARNING: Removing unreachable block (ram,0x01253d58) */
/* WARNING: Removing unreachable block (ram,0x01253d6c) */
/* WARNING: Removing unreachable block (ram,0x01253d74) */
/* WARNING: Removing unreachable block (ram,0x01253d78) */
/* WARNING: Removing unreachable block (ram,0x01253d9c) */
/* WARNING: Removing unreachable block (ram,0x01253dac) */
/* WARNING: Removing unreachable block (ram,0x01253dd4) */
/* WARNING: Removing unreachable block (ram,0x01253dec) */
/* WARNING: Removing unreachable block (ram,0x01253e00) */
/* WARNING: Removing unreachable block (ram,0x01253e34) */
/* WARNING: Removing unreachable block (ram,0x01253d94) */
/* WARNING: Removing unreachable block (ram,0x01253960) */
/* WARNING: Removing unreachable block (ram,0x012539e0) */
/* WARNING: Removing unreachable block (ram,0x012539e4) */
/* WARNING: Removing unreachable block (ram,0x0125396c) */
/* WARNING: Removing unreachable block (ram,0x01253a08) */
/* WARNING: Removing unreachable block (ram,0x01253a24) */
/* WARNING: Removing unreachable block (ram,0x01253a44) */
/* WARNING: Removing unreachable block (ram,0x01253974) */
/* WARNING: Removing unreachable block (ram,0x0125397c) */
/* WARNING: Removing unreachable block (ram,0x01253980) */
/* WARNING: Removing unreachable block (ram,0x012539ac) */
/* WARNING: Removing unreachable block (ram,0x012539b4) */
/* WARNING: Removing unreachable block (ram,0x012539b8) */
/* WARNING: Removing unreachable block (ram,0x01253a50) */
/* WARNING: Removing unreachable block (ram,0x01253a64) */
/* WARNING: Removing unreachable block (ram,0x01253a74) */
/* WARNING: Removing unreachable block (ram,0x01253b40) */
/* WARNING: Removing unreachable block (ram,0x01253b58) */
/* WARNING: Removing unreachable block (ram,0x01253b60) */
/* WARNING: Removing unreachable block (ram,0x01253b64) */
/* WARNING: Removing unreachable block (ram,0x01253b7c) */
/* WARNING: Removing unreachable block (ram,0x01253ba8) */
/* WARNING: Removing unreachable block (ram,0x01253bb8) */
/* WARNING: Removing unreachable block (ram,0x01253b80) */
/* WARNING: Removing unreachable block (ram,0x01253ba0) */
/* WARNING: Removing unreachable block (ram,0x01253bbc) */
/* WARNING: Removing unreachable block (ram,0x01253bc8) */
/* WARNING: Removing unreachable block (ram,0x01253bd8) */
/* WARNING: Removing unreachable block (ram,0x01253a7c) */
/* WARNING: Removing unreachable block (ram,0x01253a84) */
/* WARNING: Removing unreachable block (ram,0x01253a94) */
/* WARNING: Removing unreachable block (ram,0x01253aa4) */
/* WARNING: Removing unreachable block (ram,0x01253ab4) */
/* WARNING: Removing unreachable block (ram,0x01253ad4) */
/* WARNING: Removing unreachable block (ram,0x01253adc) */
/* WARNING: Removing unreachable block (ram,0x01253ae0) */
/* WARNING: Removing unreachable block (ram,0x01253b04) */
/* WARNING: Removing unreachable block (ram,0x01253b0c) */
/* WARNING: Removing unreachable block (ram,0x01253b14) */
/* WARNING: Removing unreachable block (ram,0x01253898) */
/* WARNING: Removing unreachable block (ram,0x0125389c) */
/* WARNING: Removing unreachable block (ram,0x012538b4) */
/* WARNING: Removing unreachable block (ram,0x012538c4) */
/* WARNING: Removing unreachable block (ram,0x012538ec) */
/* WARNING: Removing unreachable block (ram,0x012538fc) */
/* WARNING: Removing unreachable block (ram,0x01253924) */
/* WARNING: Removing unreachable block (ram,0x01253950) */
/* WARNING: Removing unreachable block (ram,0x0125351c) */
/* WARNING: Removing unreachable block (ram,0x01253534) */
/* WARNING: Removing unreachable block (ram,0x0125353c) */
/* WARNING: Removing unreachable block (ram,0x01253544) */
/* WARNING: Removing unreachable block (ram,0x01253be4) */
/* WARNING: Removing unreachable block (ram,0x01253558) */
/* WARNING: Removing unreachable block (ram,0x0125355c) */
/* WARNING: Removing unreachable block (ram,0x0125356c) */
/* WARNING: Removing unreachable block (ram,0x01253594) */
/* WARNING: Removing unreachable block (ram,0x012535ac) */
/* WARNING: Removing unreachable block (ram,0x012535c8) */
/* WARNING: Removing unreachable block (ram,0x012535dc) */
/* WARNING: Removing unreachable block (ram,0x012535f8) */
/* WARNING: Removing unreachable block (ram,0x01253624) */
/* WARNING: Removing unreachable block (ram,0x01253640) */
/* WARNING: Removing unreachable block (ram,0x01253658) */
/* WARNING: Removing unreachable block (ram,0x012536e4) */
/* WARNING: Removing unreachable block (ram,0x0125370c) */
/* WARNING: Removing unreachable block (ram,0x0125372c) */
/* WARNING: Removing unreachable block (ram,0x01253734) */
/* WARNING: Removing unreachable block (ram,0x0125373c) */
/* WARNING: Removing unreachable block (ram,0x01253754) */
/* WARNING: Removing unreachable block (ram,0x01253760) */
/* WARNING: Removing unreachable block (ram,0x0125377c) */
/* WARNING: Removing unreachable block (ram,0x0125378c) */
/* WARNING: Removing unreachable block (ram,0x012537a4) */
/* WARNING: Removing unreachable block (ram,0x012537c4) */
/* WARNING: Removing unreachable block (ram,0x012537ec) */
/* WARNING: Removing unreachable block (ram,0x01253804) */
/* WARNING: Removing unreachable block (ram,0x01253820) */
/* WARNING: Removing unreachable block (ram,0x01253854) */
/* WARNING: Removing unreachable block (ram,0x01253888) */
/* WARNING: Removing unreachable block (ram,0x02413984) */
/* WARNING: Removing unreachable block (ram,0x02413914) */
/* WARNING: Removing unreachable block (ram,0x02413930) */
/* WARNING: Removing unreachable block (ram,0x0241391c) */
/* WARNING: Removing unreachable block (ram,0x024129cc) */
/* WARNING: Removing unreachable block (ram,0x024129f0) */
/* WARNING: Removing unreachable block (ram,0x02412a08) */
/* WARNING: Removing unreachable block (ram,0x02412a3c) */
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
/* WARNING: Removing unreachable block (ram,0x02412bd4) */
/* WARNING: Removing unreachable block (ram,0x02412bec) */
/* WARNING: Removing unreachable block (ram,0x02412c18) */
/* WARNING: Removing unreachable block (ram,0x02412c38) */
/* WARNING: Removing unreachable block (ram,0x02412c50) */
/* WARNING: Removing unreachable block (ram,0x02412c7c) */
/* WARNING: Removing unreachable block (ram,0x02412c9c) */
/* WARNING: Removing unreachable block (ram,0x02412cb4) */
/* WARNING: Removing unreachable block (ram,0x02412cbc) */
/* WARNING: Removing unreachable block (ram,0x02412cc4) */
/* WARNING: Removing unreachable block (ram,0x02412cdc) */
/* WARNING: Removing unreachable block (ram,0x02412d18) */
/* WARNING: Removing unreachable block (ram,0x02412d3c) */
/* WARNING: Removing unreachable block (ram,0x02412d54) */
/* WARNING: Removing unreachable block (ram,0x02412cf8) */
/* WARNING: Removing unreachable block (ram,0x02412d08) */
/* WARNING: Removing unreachable block (ram,0x02412c58) */
/* WARNING: Removing unreachable block (ram,0x02412bf4) */
/* WARNING: Removing unreachable block (ram,0x02412a10) */
/* WARNING: Removing unreachable block (ram,0x01253330) */
/* WARNING: Removing unreachable block (ram,0x01253338) */
/* WARNING: Removing unreachable block (ram,0x01253344) */
/* WARNING: Removing unreachable block (ram,0x0125335c) */
/* WARNING: Removing unreachable block (ram,0x01253384) */
/* WARNING: Removing unreachable block (ram,0x01253390) */
/* WARNING: Removing unreachable block (ram,0x012533b0) */
/* WARNING: Removing unreachable block (ram,0x012533bc) */
/* WARNING: Removing unreachable block (ram,0x012533d4) */
/* WARNING: Removing unreachable block (ram,0x012533e0) */
/* WARNING: Removing unreachable block (ram,0x0125340c) */
/* WARNING: Removing unreachable block (ram,0x012530a8) */
/* WARNING: Removing unreachable block (ram,0x012530c4) */
/* WARNING: Removing unreachable block (ram,0x012530cc) */
/* WARNING: Removing unreachable block (ram,0x012530d0) */
/* WARNING: Removing unreachable block (ram,0x012530f8) */
/* WARNING: Removing unreachable block (ram,0x01253100) */
/* WARNING: Removing unreachable block (ram,0x0125310c) */
/* WARNING: Removing unreachable block (ram,0x01253124) */
/* WARNING: Removing unreachable block (ram,0x01253130) */
/* WARNING: Removing unreachable block (ram,0x01253144) */
/* WARNING: Removing unreachable block (ram,0x01253150) */
/* WARNING: Removing unreachable block (ram,0x01253168) */
/* WARNING: Removing unreachable block (ram,0x01253188) */
/* WARNING: Removing unreachable block (ram,0x01253190) */
/* WARNING: Removing unreachable block (ram,0x01253198) */
/* WARNING: Removing unreachable block (ram,0x012531b0) */
/* WARNING: Removing unreachable block (ram,0x012531d0) */
/* WARNING: Removing unreachable block (ram,0x012531dc) */
/* WARNING: Removing unreachable block (ram,0x012531f4) */
/* WARNING: Removing unreachable block (ram,0x0125321c) */
/* WARNING: Removing unreachable block (ram,0x0125323c) */
/* WARNING: Removing unreachable block (ram,0x01253248) */
/* WARNING: Removing unreachable block (ram,0x01253260) */
/* WARNING: Removing unreachable block (ram,0x01253288) */
/* WARNING: Removing unreachable block (ram,0x01253294) */
/* WARNING: Removing unreachable block (ram,0x012532b4) */
/* WARNING: Removing unreachable block (ram,0x012532c0) */
/* WARNING: Removing unreachable block (ram,0x012532d8) */
/* WARNING: Removing unreachable block (ram,0x012532ec) */
/* WARNING: Removing unreachable block (ram,0x01253320) */
/* WARNING: Removing unreachable block (ram,0x012530e4) */
/* WARNING: Removing unreachable block (ram,0x01252be0) */
/* WARNING: Removing unreachable block (ram,0x01252bf8) */
/* WARNING: Removing unreachable block (ram,0x01252c00) */
/* WARNING: Removing unreachable block (ram,0x01252c08) */
/* WARNING: Removing unreachable block (ram,0x01252c1c) */
/* WARNING: Removing unreachable block (ram,0x01252c20) */
/* WARNING: Removing unreachable block (ram,0x01252c30) */
/* WARNING: Removing unreachable block (ram,0x01252c48) */
/* WARNING: Removing unreachable block (ram,0x01252c5c) */
/* WARNING: Removing unreachable block (ram,0x01252c80) */
/* WARNING: Removing unreachable block (ram,0x01252c98) */
/* WARNING: Removing unreachable block (ram,0x01252d00) */
/* WARNING: Removing unreachable block (ram,0x01252cc0) */
/* WARNING: Removing unreachable block (ram,0x01252cd4) */
/* WARNING: Removing unreachable block (ram,0x01252cdc) */
/* WARNING: Removing unreachable block (ram,0x01252ce0) */
/* WARNING: Removing unreachable block (ram,0x01252d04) */
/* WARNING: Removing unreachable block (ram,0x01252d14) */
/* WARNING: Removing unreachable block (ram,0x01252d3c) */
/* WARNING: Removing unreachable block (ram,0x01252d54) */
/* WARNING: Removing unreachable block (ram,0x01252d68) */
/* WARNING: Removing unreachable block (ram,0x01252d9c) */
/* WARNING: Removing unreachable block (ram,0x01252cfc) */
/* WARNING: Removing unreachable block (ram,0x0126c3c4) */
/* WARNING: Removing unreachable block (ram,0x0126c3d8) */
/* WARNING: Removing unreachable block (ram,0x0126c3e0) */
/* WARNING: Removing unreachable block (ram,0x0126c3e8) */
/* WARNING: Removing unreachable block (ram,0x0126c3f4) */
/* WARNING: Removing unreachable block (ram,0x0126bf94) */
/* WARNING: Removing unreachable block (ram,0x0126bfac) */
/* WARNING: Removing unreachable block (ram,0x0126bfb4) */
/* WARNING: Removing unreachable block (ram,0x0126bfbc) */
/* WARNING: Removing unreachable block (ram,0x0126c3fc) */
/* WARNING: Removing unreachable block (ram,0x0126bfd0) */
/* WARNING: Removing unreachable block (ram,0x0126bfec) */
/* WARNING: Removing unreachable block (ram,0x0126c090) */
/* WARNING: Removing unreachable block (ram,0x0126c094) */
/* WARNING: Removing unreachable block (ram,0x0126c0b4) */
/* WARNING: Removing unreachable block (ram,0x0126c0f0) */
/* WARNING: Removing unreachable block (ram,0x0126c104) */
/* WARNING: Removing unreachable block (ram,0x0126c11c) */
/* WARNING: Removing unreachable block (ram,0x0126c13c) */
/* WARNING: Removing unreachable block (ram,0x0126c144) */
/* WARNING: Removing unreachable block (ram,0x0126c14c) */
/* WARNING: Removing unreachable block (ram,0x0126c190) */
/* WARNING: Removing unreachable block (ram,0x0126c21c) */
/* WARNING: Removing unreachable block (ram,0x0126c244) */
/* WARNING: Removing unreachable block (ram,0x0126c25c) */
/* WARNING: Removing unreachable block (ram,0x0126c284) */
/* WARNING: Removing unreachable block (ram,0x0126c290) */
/* WARNING: Removing unreachable block (ram,0x0126c2b8) */
/* WARNING: Removing unreachable block (ram,0x0126c2d0) */
/* WARNING: Removing unreachable block (ram,0x0126c2e4) */
/* WARNING: Removing unreachable block (ram,0x0126c2ec) */
/* WARNING: Removing unreachable block (ram,0x0126c304) */
/* WARNING: Removing unreachable block (ram,0x0126c314) */
/* WARNING: Removing unreachable block (ram,0x0126c320) */
/* WARNING: Removing unreachable block (ram,0x0126c33c) */
/* WARNING: Removing unreachable block (ram,0x0126c344) */
/* WARNING: Removing unreachable block (ram,0x0126c34c) */
/* WARNING: Removing unreachable block (ram,0x0126c358) */
/* WARNING: Removing unreachable block (ram,0x0126c360) */
/* WARNING: Removing unreachable block (ram,0x0126c368) */
/* WARNING: Removing unreachable block (ram,0x0126c374) */
/* WARNING: Removing unreachable block (ram,0x0126c3b0) */
/* WARNING: Removing unreachable block (ram,0x0126c3b4) */
/* WARNING: Removing unreachable block (ram,0x0126be0c) */
/* WARNING: Removing unreachable block (ram,0x0126bd04) */
/* WARNING: Removing unreachable block (ram,0x0126bd1c) */
/* WARNING: Removing unreachable block (ram,0x0126bd24) */
/* WARNING: Removing unreachable block (ram,0x0126bd2c) */
/* WARNING: Removing unreachable block (ram,0x0126bd40) */
/* WARNING: Removing unreachable block (ram,0x0126bd58) */
/* WARNING: Removing unreachable block (ram,0x0126bd6c) */
/* WARNING: Removing unreachable block (ram,0x0126bd74) */
/* WARNING: Removing unreachable block (ram,0x0126bd78) */
/* WARNING: Removing unreachable block (ram,0x0126be10) */
/* WARNING: Removing unreachable block (ram,0x0126be14) */
/* WARNING: Removing unreachable block (ram,0x0126be30) */
/* WARNING: Removing unreachable block (ram,0x0126be54) */
/* WARNING: Removing unreachable block (ram,0x0126be70) */
/* WARNING: Removing unreachable block (ram,0x0126be7c) */
/* WARNING: Removing unreachable block (ram,0x0126bd88) */
/* WARNING: Removing unreachable block (ram,0x0126bd8c) */
/* WARNING: Removing unreachable block (ram,0x0126bd9c) */
/* WARNING: Removing unreachable block (ram,0x0126bdb4) */
/* WARNING: Removing unreachable block (ram,0x0126bdc8) */
/* WARNING: Removing unreachable block (ram,0x0126bdfc) */
/* WARNING: Removing unreachable block (ram,0x0126bb10) */
/* WARNING: Removing unreachable block (ram,0x0126ba08) */
/* WARNING: Removing unreachable block (ram,0x0126ba20) */
/* WARNING: Removing unreachable block (ram,0x0126ba28) */
/* WARNING: Removing unreachable block (ram,0x0126ba30) */
/* WARNING: Removing unreachable block (ram,0x0126ba44) */
/* WARNING: Removing unreachable block (ram,0x0126ba5c) */
/* WARNING: Removing unreachable block (ram,0x0126ba70) */
/* WARNING: Removing unreachable block (ram,0x0126ba78) */
/* WARNING: Removing unreachable block (ram,0x0126ba7c) */
/* WARNING: Removing unreachable block (ram,0x0126bb14) */
/* WARNING: Removing unreachable block (ram,0x0126bb18) */
/* WARNING: Removing unreachable block (ram,0x0126bb34) */
/* WARNING: Removing unreachable block (ram,0x0126bb58) */
/* WARNING: Removing unreachable block (ram,0x0126bb74) */
/* WARNING: Removing unreachable block (ram,0x0126bb88) */
/* WARNING: Removing unreachable block (ram,0x0126bb90) */
/* WARNING: Removing unreachable block (ram,0x0126ba8c) */
/* WARNING: Removing unreachable block (ram,0x0126ba90) */
/* WARNING: Removing unreachable block (ram,0x0126baa0) */
/* WARNING: Removing unreachable block (ram,0x0126bab8) */
/* WARNING: Removing unreachable block (ram,0x0126bacc) */
/* WARNING: Removing unreachable block (ram,0x0126bb00) */
/* WARNING: Removing unreachable block (ram,0x024138fc) */
/* WARNING: Removing unreachable block (ram,0x02413934) */
/* WARNING: Removing unreachable block (ram,0x02413950) */
/* WARNING: Removing unreachable block (ram,0x02413968) */
/* WARNING: Removing unreachable block (ram,0x020d5fe0) */
/* WARNING: Removing unreachable block (ram,0x0126b7e8) */
/* WARNING: Removing unreachable block (ram,0x0126b800) */
/* WARNING: Removing unreachable block (ram,0x0126b808) */
/* WARNING: Removing unreachable block (ram,0x0126b810) */
/* WARNING: Removing unreachable block (ram,0x0126b824) */
/* WARNING: Removing unreachable block (ram,0x0126b828) */
/* WARNING: Removing unreachable block (ram,0x0126b844) */
/* WARNING: Removing unreachable block (ram,0x0126b864) */
/* WARNING: Removing unreachable block (ram,0x0126b87c) */
/* WARNING: Removing unreachable block (ram,0x0126b890) */
/* WARNING: Removing unreachable block (ram,0x0126b89c) */
/* WARNING: Removing unreachable block (ram,0x01252eb0) */
/* WARNING: Removing unreachable block (ram,0x01252eb4) */
/* WARNING: Removing unreachable block (ram,0x01252ec4) */
/* WARNING: Removing unreachable block (ram,0x01252ed4) */
/* WARNING: Removing unreachable block (ram,0x01252ee0) */
/* WARNING: Removing unreachable block (ram,0x01252efc) */
/* WARNING: Removing unreachable block (ram,0x01252f14) */
/* WARNING: Removing unreachable block (ram,0x01252f20) */
/* WARNING: Removing unreachable block (ram,0x01252f3c) */
/* WARNING: Removing unreachable block (ram,0x01252f4c) */
/* WARNING: Removing unreachable block (ram,0x01252f60) */
/* WARNING: Removing unreachable block (ram,0x01252f94) */
/* WARNING: Removing unreachable block (ram,0x01252f9c) */
/* WARNING: Removing unreachable block (ram,0x01252fa0) */
/* WARNING: Removing unreachable block (ram,0x01252fb8) */
/* WARNING: Removing unreachable block (ram,0x01345938) */
/* WARNING: Removing unreachable block (ram,0x01345940) */
/* WARNING: Removing unreachable block (ram,0x01345220) */
/* WARNING: Removing unreachable block (ram,0x013452b8) */
/* WARNING: Removing unreachable block (ram,0x013452c4) */
/* WARNING: Removing unreachable block (ram,0x013452cc) */
/* WARNING: Removing unreachable block (ram,0x013452d4) */
/* WARNING: Removing unreachable block (ram,0x013452e0) */
/* WARNING: Removing unreachable block (ram,0x01345330) */
/* WARNING: Removing unreachable block (ram,0x0134533c) */
/* WARNING: Removing unreachable block (ram,0x0134563c) */
/* WARNING: Removing unreachable block (ram,0x01345a54) */
/* WARNING: Removing unreachable block (ram,0x01345a60) */
/* WARNING: Removing unreachable block (ram,0x01345a6c) */
/* WARNING: Removing unreachable block (ram,0x013450d0) */
/* WARNING: Removing unreachable block (ram,0x013450d8) */
/* WARNING: Removing unreachable block (ram,0x01345208) */
/* WARNING: Removing unreachable block (ram,0x0134521c) */
/* WARNING: Removing unreachable block (ram,0x01345228) */
/* WARNING: Removing unreachable block (ram,0x013450f0) */
/* WARNING: Removing unreachable block (ram,0x013450f8) */
/* WARNING: Removing unreachable block (ram,0x01345104) */
/* WARNING: Removing unreachable block (ram,0x01345110) */
/* WARNING: Removing unreachable block (ram,0x01345118) */
/* WARNING: Removing unreachable block (ram,0x01345128) */
/* WARNING: Removing unreachable block (ram,0x0134513c) */
/* WARNING: Removing unreachable block (ram,0x01345148) */
/* WARNING: Removing unreachable block (ram,0x01345154) */
/* WARNING: Removing unreachable block (ram,0x01345168) */
/* WARNING: Removing unreachable block (ram,0x01345170) */
/* WARNING: Removing unreachable block (ram,0x01345178) */
/* WARNING: Removing unreachable block (ram,0x013451d4) */
/* WARNING: Removing unreachable block (ram,0x013451d8) */
/* WARNING: Removing unreachable block (ram,0x013451e0) */
/* WARNING: Removing unreachable block (ram,0x013451e4) */
/* WARNING: Removing unreachable block (ram,0x013451f8) */
/* WARNING: Removing unreachable block (ram,0x013451a8) */
/* WARNING: Removing unreachable block (ram,0x013451ac) */
/* WARNING: Removing unreachable block (ram,0x013451b4) */
/* WARNING: Removing unreachable block (ram,0x013451b8) */
/* WARNING: Removing unreachable block (ram,0x013451cc) */
/* WARNING: Removing unreachable block (ram,0x013451fc) */
/* WARNING: Removing unreachable block (ram,0x01345354) */
/* WARNING: Removing unreachable block (ram,0x01345360) */
/* WARNING: Removing unreachable block (ram,0x01345374) */
/* WARNING: Removing unreachable block (ram,0x0134537c) */
/* WARNING: Removing unreachable block (ram,0x01345388) */
/* WARNING: Removing unreachable block (ram,0x013453a4) */
/* WARNING: Removing unreachable block (ram,0x013453b0) */
/* WARNING: Removing unreachable block (ram,0x013453cc) */
/* WARNING: Removing unreachable block (ram,0x013453d8) */
/* WARNING: Removing unreachable block (ram,0x013453fc) */
/* WARNING: Removing unreachable block (ram,0x01345408) */
/* WARNING: Removing unreachable block (ram,0x01345424) */
/* WARNING: Removing unreachable block (ram,0x01345430) */
/* WARNING: Removing unreachable block (ram,0x0134544c) */
/* WARNING: Removing unreachable block (ram,0x01345460) */
/* WARNING: Removing unreachable block (ram,0x01345474) */
/* WARNING: Removing unreachable block (ram,0x01345488) */
/* WARNING: Removing unreachable block (ram,0x01345494) */
/* WARNING: Removing unreachable block (ram,0x013454a8) */
/* WARNING: Removing unreachable block (ram,0x013454bc) */
/* WARNING: Removing unreachable block (ram,0x013454c8) */
/* WARNING: Removing unreachable block (ram,0x013454dc) */
/* WARNING: Removing unreachable block (ram,0x013454e8) */
/* WARNING: Removing unreachable block (ram,0x013454fc) */
/* WARNING: Removing unreachable block (ram,0x01345504) */
/* WARNING: Removing unreachable block (ram,0x01345518) */
/* WARNING: Removing unreachable block (ram,0x01345528) */
/* WARNING: Removing unreachable block (ram,0x0134552c) */
/* WARNING: Removing unreachable block (ram,0x01345540) */
/* WARNING: Removing unreachable block (ram,0x01345550) */
/* WARNING: Removing unreachable block (ram,0x01345554) */
/* WARNING: Removing unreachable block (ram,0x01345568) */
/* WARNING: Removing unreachable block (ram,0x01345578) */
/* WARNING: Removing unreachable block (ram,0x01345584) */
/* WARNING: Removing unreachable block (ram,0x01345590) */
/* WARNING: Removing unreachable block (ram,0x013455a0) */
/* WARNING: Removing unreachable block (ram,0x013455a8) */
/* WARNING: Removing unreachable block (ram,0x013455b8) */
/* WARNING: Removing unreachable block (ram,0x013455e0) */
/* WARNING: Removing unreachable block (ram,0x01345608) */
/* WARNING: Removing unreachable block (ram,0x01345610) */
/* WARNING: Removing unreachable block (ram,0x01345614) */
/* WARNING: Removing unreachable block (ram,0x01345628) */
/* WARNING: Removing unreachable block (ram,0x01345634) */
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulong BoardScreen__InitBoardConfidence(long param_1)

{
  undefined4 uVar1;
  short sVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  undefined1 auVar11 [16];
  undefined1 auVar12 [16];
  uint uVar13;
  undefined1 *puVar14;
  bool bVar15;
  int iVar16;
  long *******ppppppplVar17;
  long *******ppppppplVar18;
  long *******ppppppplVar19;
  ulong uVar20;
  ulong uVar21;
  ulong uVar22;
  long ******pppppplVar23;
  long lVar24;
  long *plVar25;
  ulong uVar26;
  undefined8 uVar27;
  long *******ppppppplVar28;
  long *******ppppppplVar29;
  long *plVar30;
  long ******pppppplVar31;
  undefined8 *puVar32;
  int extraout_w1;
  ulong extraout_x1;
  long *******ppppppplVar33;
  long *******ppppppplVar34;
  long *******ppppppplVar35;
  ulong in_x7;
  long lVar36;
  long *****ppppplVar37;
  undefined8 *puVar38;
  long ****pppplVar39;
  int *piVar40;
  uint *puVar41;
  undefined *unaff_x19;
  long *******ppppppplVar42;
  undefined8 uVar43;
  undefined8 unaff_x20;
  long *******unaff_x21;
  long *******unaff_x22;
  int iVar44;
  long *******unaff_x23;
  long *******ppppppplVar45;
  long *******unaff_x24;
  long *******ppppppplVar46;
  long *******ppppppplVar47;
  long *******unaff_x25;
  long *******unaff_x26;
  undefined8 *unaff_x27;
  undefined8 *unaff_x28;
  undefined8 *******pppppppuVar48;
  undefined8 unaff_x29;
  undefined *puVar49;
  long ******extraout_d0;
  long ******unaff_d8;
  undefined8 unaff_d9;
  undefined1 auVar50 [16];
  undefined1 auVar51 [16];
  undefined1 auVar52 [16];
  undefined1 auVar53 [16];
  undefined1 auVar54 [16];
  undefined1 auVar55 [16];
  undefined1 auVar56 [16];
  long *******in_stack_00000000;
  undefined8 ******ppppppuStack0000000000000020;
  undefined8 in_stack_00000028;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  ulong uStack_138;
  long *plStack_130;
  long *******ppppppplStack_128;
  long *******ppppppplStack_120;
  long *******ppppppplStack_118;
  long *******ppppppplStack_110;
  long *******ppppppplStack_108;
  long *******ppppppplStack_100;
  undefined8 uStack_f8;
  long *plStack_f0;
  long *******ppppppplStack_e8;
  undefined8 *******pppppppuStack_e0;
  undefined8 uStack_d8;
  long *******ppppppplStack_c8;
  long *******ppppppplStack_c0;
  long *******ppppppplStack_b8;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_68;
  undefined8 in_stack_ffffffffffffffc8;
  
  if (param_1 != 0) {
    uVar26 = func_0x014d55f8(param_1,0);
    if (((uint)uVar26 & 0xffff) == ((uint)unaff_x20 & 0xffff)) {
      if ((bRam0000000003d7065c & 1) == 0) {
        func_0x010ec578(0xba3b);
        bRam0000000003d7065c = 1;
      }
      if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar36 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
      if (lVar36 == 0) goto code_r0x01345a70;
      if (*(char *)(lVar36 + 0x2c) != '\0') {
        unaff_x19 = &DAT_03e04358;
        if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar26 = _DAT_03e04358;
        lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 8);
        if (lVar36 != 0) {
          *(undefined4 *)(lVar36 + 0x18) = 9;
          return uVar26;
        }
        goto code_r0x01345a70;
      }
      uVar43 = *(undefined8 *)(unaff_x19 + 0x1c0);
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar26 = func_0x025dc104(uVar43,0,0);
      if ((uVar26 & 1) != 0) {
        if (*(long *)(unaff_x19 + 0x1c0) == 0) goto code_r0x01345a70;
        if (*(char *)(*(long *)(unaff_x19 + 0x1c0) + 0xa2) != '\0') {
          return uVar26;
        }
      }
      if (((*(byte *)(_DAT_03ddc0a0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03ddc0a0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      func_0x016ac000(9,0);
      unaff_x26 = (long *******)&DAT_03e04358;
      if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
      if (lVar36 == 0) goto code_r0x01345a70;
      unaff_x28 = (undefined8 *)&DAT_03ddabb8;
      uVar26 = func_0x0285bd24(lVar36,9,_DAT_03ddabb8);
      if ((uVar26 & 1) == 0) {
        func_0x01348ed8();
      }
      if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 8);
      if (lVar36 == 0) goto code_r0x01345a70;
      uVar1 = *(undefined4 *)(lVar36 + 0x18);
      if (((*(byte *)(_DAT_03dd7fe0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dd7fe0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar26 = func_0x012fe03c(uVar1,0);
      in_stack_ffffffffffffffc8 = 0;
      if ((uVar26 & 0xff) == 0) {
code_r0x01344e28:
        bVar15 = true;
      }
      else {
        if (((*(byte *)(_DAT_03dd7fe0 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dd7fe0 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar22 = func_0x012fe03c(9,0);
        if ((uVar22 & 0xff) == 0) goto code_r0x01344e28;
        bVar15 = (int)(uVar26 >> 0x20) != (int)(uVar22 >> 0x20);
      }
      uStack_80 = (long *******)(ulong)(uint)uStack_80;
      if (!bVar15) goto code_r0x01345310;
      if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
      if (lVar36 != 0) {
        unaff_x27 = (undefined8 *)&DAT_03da9c78;
        lVar36 = func_0x0285b6e4(lVar36,_DAT_03da9c78);
        if (lVar36 != 0) {
          func_0x0254e95c(&uStack_78,lVar36,_DAT_03d926e8);
          unaff_x25 = (long *******)&DAT_03dd3d38;
          while (uVar26 = func_0x018e4c68((long)register0x00000008 + -0x60,_DAT_03ddc928),
                (uVar26 & 1) != 0) {
            if ((int)uStack_68 != 0x65) {
              if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
                func_0x010ec624();
              }
              lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
              if (lVar36 == 0) goto code_r0x01345a74;
              lVar36 = func_0x0285b9b4(lVar36,(ulong)uStack_68 & 0xffffffff,_DAT_03dd3d38);
              if (lVar36 == 0) goto code_r0x01345a78;
              uVar26 = func_0x02416978(lVar36,0);
              if ((uVar26 & 1) != 0) {
                if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
                if (lVar36 == 0) goto code_r0x01345a7c;
                lVar36 = func_0x0285b9b4(lVar36,(ulong)uStack_68 & 0xffffffff,_DAT_03dd3d38);
                if (lVar36 == 0) goto code_r0x01345a80;
                func_0x02416928(lVar36,0,0);
              }
            }
          }
          func_0x018e4c64((long)register0x00000008 + -0x60,_DAT_03d8ac40);
          goto code_r0x01344f68;
        }
      }
code_r0x01345a70:
      func_0x010ec648();
code_r0x01345a74:
      func_0x010ec648();
code_r0x01345a78:
      func_0x010ec648();
code_r0x01345a7c:
      func_0x010ec648();
code_r0x01345a80:
      func_0x010ec648();
      if (extraout_w1 == 1) {
        plVar25 = (long *)func_0x00e8b870();
        lVar36 = *plVar25;
        func_0x00e8b2c0();
        func_0x018e4c64((long)register0x00000008 + -0x60,_DAT_03d8ac40);
        if (lVar36 == 0) {
code_r0x01344f68:
          iVar44 = 0;
          uStack_80 = (long *******)((ulong)uStack_80 & 0xffffffff00000000);
          do {
            pppppplVar23 = *unaff_x26;
            if (((*(byte *)((long)pppppplVar23 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(pppppplVar23 + 0x1c) == 0)) {
              func_0x010ec624();
              pppppplVar23 = *unaff_x26;
            }
            if (pppppplVar23[0x17][2] == (long ****)0x0) goto code_r0x01345a70;
            uVar43 = func_0x0285b6e4(pppppplVar23[0x17][2],*unaff_x27);
            iVar16 = func_0x023be150(uVar43,0);
            if (iVar16 < iVar44) goto code_r0x01345310;
            pppppplVar23 = *unaff_x26;
            if (((*(byte *)((long)pppppplVar23 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(pppppplVar23 + 0x1c) == 0)) {
              func_0x010ec624();
              pppppplVar23 = *unaff_x26;
            }
            if (pppppplVar23[0x17][2] == (long ****)0x0) goto code_r0x01345a70;
            uVar26 = func_0x0285bd24(pppppplVar23[0x17][2],iVar44,*unaff_x28);
            if ((iVar44 == 9) && ((uVar26 & 1) != 0)) {
              pppppplVar23 = *unaff_x26;
              if (((*(byte *)((long)pppppplVar23 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(pppppplVar23 + 0x1c) == 0)) {
                func_0x010ec624();
                pppppplVar23 = *unaff_x26;
              }
              if ((pppppplVar23[0x17][2] == (long ****)0x0) ||
                 (lVar36 = func_0x0285b9b4(pppppplVar23[0x17][2],9,*unaff_x25), lVar36 == 0))
              goto code_r0x01345a70;
              uVar26 = func_0x02416978(lVar36,0);
              if ((uVar26 & 1) == 0) {
                pppppplVar23 = *unaff_x26;
                if (((*(byte *)((long)pppppplVar23 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(pppppplVar23 + 0x1c) == 0)) {
                  func_0x010ec624();
                  pppppplVar23 = *unaff_x26;
                }
                if ((pppppplVar23[0x17][2] == (long ****)0x0) ||
                   (lVar36 = func_0x0285b9b4(pppppplVar23[0x17][2],9,*unaff_x25), lVar36 == 0))
                goto code_r0x01345a70;
                func_0x02416928(lVar36,1,0);
                if (*(long *)(unaff_x19 + 600) == 0) goto code_r0x01345a70;
                uVar26 = func_0x02416978(*(long *)(unaff_x19 + 600),0);
                if ((uVar26 & 1) == 0) {
                  if (*(long *)(unaff_x19 + 600) == 0) goto code_r0x01345a70;
                  func_0x02416928(*(long *)(unaff_x19 + 600),1,0);
                }
                uVar43 = *(undefined8 *)(unaff_x19 + 0x428);
                if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
                   (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
                  func_0x010ec624();
                }
                uVar26 = func_0x025dc104(uVar43,0,0);
                if ((uVar26 & 1) != 0) {
                  if ((*(long *)(unaff_x19 + 0x428) == 0) ||
                     (lVar36 = func_0x02416ef0(*(long *)(unaff_x19 + 0x428),0), lVar36 == 0))
                  goto code_r0x01345a70;
                  func_0x02416928(lVar36,0,0);
                }
              }
            }
            iVar44 = iVar44 + 1;
          } while( true );
        }
        func_0x010ec614(lVar36,0);
      }
      lVar36 = func_0x00e8b210();
      if ((bRam0000000003d70656 & 1) == 0) {
        func_0x010ec578(0xba6c);
        bRam0000000003d70656 = 1;
      }
      uVar43 = *(undefined8 *)(lVar36 + 0x428);
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar26 = func_0x025dbd7c(uVar43,0);
      *(undefined8 *)(lVar36 + 0x428) = 0;
      *(undefined8 *)(lVar36 + 0x1c0) = 0;
      return uVar26;
    }
    sVar2 = (short)unaff_x20;
    unaff_x21 = (long *******)(ulong)(uint)(int)sVar2;
    if (sVar2 < 1) {
      return uVar26;
    }
    *(short *)(unaff_x19 + 0x2e8) = sVar2;
    lVar36 = func_0x0124d9f8(0);
    if (lVar36 != 0) {
      uVar26 = 0;
      in_stack_00000000 = unaff_x22;
      if ((bRam0000000003d702a8 & 1) == 0) {
        func_0x010ec578(0x7692);
        bRam0000000003d702a8 = 1;
      }
      ppppppplVar46 = _DAT_03def2a0;
      uVar43 = _DAT_03dc1b70;
      if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      lVar24 = func_0x0133b538(0);
      if (lVar24 == 0) {
        auVar55 = func_0x010ec648();
        pppppppuVar48 = (undefined8 *******)((long)register0x00000008 + -0x20);
        unaff_x21 = (long *******)(uVar26 & 0xffffffff);
        uVar22 = auVar55._8_8_ & 0xffffffff;
        auVar56._8_8_ = auVar55._0_8_;
        auVar56._0_8_ = uVar22;
        if ((bRam0000000003d702a9 & 1) == 0) {
          func_0x010ec578(0x7696);
          bRam0000000003d702a9 = 1;
        }
        unaff_x23 = (long *******)func_0x010ec640(_DAT_03dad0c0);
        func_0x01392a38(unaff_x23,0);
        uStack_68 = (long *******)0x0;
        if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
          func_0x010ec624();
        }
        uVar20 = func_0x013e1e30(uVar22,0);
        if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03dc0ee8);
        }
        uVar21 = func_0x014d7308(0);
        ppppppplVar19 = _DAT_03def2a0;
        ppppppplVar46 = _DAT_03dccc90;
        if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
           (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
          func_0x010ec624(_DAT_03e04358);
        }
        lVar36 = func_0x0133b538(0);
        if (lVar36 == 0) {
          auVar56 = func_0x010ec648();
          plVar25 = auVar56._0_8_;
          uStack_78 = (long *******)&UNK_0126bbb0;
          unaff_x21 = (long *******)(uVar26 & 0xffffffff);
          uVar26 = auVar56._8_8_ & 0xffffffff;
          auVar56._8_8_ = plVar25;
          auVar56._0_8_ = uVar26;
          ppppppplStack_c0 = ppppppplVar19;
          ppppppplStack_b8 = ppppppplVar46;
          uStack_80 = pppppppuVar48;
          if ((bRam0000000003d702aa & 1) == 0) {
            func_0x010ec578(0x7697);
            bRam0000000003d702aa = 1;
          }
          unaff_x23 = (long *******)func_0x010ec640(_DAT_03dba100);
          func_0x01392aa4(unaff_x23,0);
          ppppppplStack_c8 = (long *******)0x0;
          if (((*(byte *)(_DAT_03dc56d8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc56d8 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          uVar22 = func_0x013e1e30(uVar26,0);
          ppppppplVar46 = (long *******)(uVar22 & 0xffffffff);
          if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dc0ee8);
          }
          uVar22 = func_0x014d7308(0);
          ppppppplVar19 = _DAT_03def2a0;
          unaff_x25 = _DAT_03dccc90;
          unaff_x24 = (long *******)(uVar22 & 0xffffffff);
          ppppppplVar47 = _DAT_03dccc90;
          if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03e04358);
          }
          lVar36 = func_0x0133b538(0);
          if (lVar36 == 0) {
            auVar55 = func_0x010ec648();
            uStack_d8 = &UNK_0126be9c;
            pppppppuVar48 = &pppppppuStack_e0;
            ppppppplStack_120 = ppppppplVar19;
            ppppppplStack_118 = ppppppplVar47;
            ppppppplStack_110 = unaff_x24;
            ppppppplStack_108 = unaff_x23;
            ppppppplStack_100 = ppppppplVar46;
            uStack_f8 = uVar26;
            plStack_f0 = plVar25;
            ppppppplStack_e8 = unaff_x21;
            pppppppuStack_e0 = (undefined8 *******)&uStack_80;
            if ((bRam0000000003d702ab & 1) == 0) {
              func_0x010ec578(0x76a9);
              bRam0000000003d702ab = 1;
            }
            ppppppplVar46 = _DAT_03def2a0;
            uVar43 = _DAT_03dd6fa8;
            auVar56._8_8_ = auVar55._8_8_;
            auVar56._0_8_ = _DAT_03dd6fa8;
            plStack_130 = (long *)0x0;
            ppppppplStack_128 = (long *******)0x0;
            uStack_138 = (ulong)(uint)uStack_138;
            if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            lVar36 = func_0x0133b538(0);
            if (lVar36 == 0) {
              uVar26 = func_0x010ec648();
              return uVar26;
            }
            ppppppplStack_128 =
                 (long *******)func_0x0134d334(lVar36,&ppppppplStack_128,uVar43,ppppppplVar46,0,0);
            if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
              func_0x010ec624(_DAT_03df6370);
            }
            uVar43 = func_0x014c38d0(_DAT_03dc5b30,0);
            auVar53._8_8_ = uVar43;
            auVar53._0_8_ = auVar55._0_8_;
            puVar49 = &UNK_0126bf94;
            puVar32 = &uStack_140;
            ppppppplVar19 = ppppppplStack_128;
            unaff_x21 = auVar55._0_8_;
            ppppppplVar46 = (long *******)&DAT_03df6370;
          }
          else {
            ppppppplVar19 =
                 (long *******)func_0x0134d334(lVar36,&ppppppplStack_c8,unaff_x25,ppppppplVar19,0,0)
            ;
            ppppppplStack_c8 = ppppppplVar19;
            uVar43 = func_0x013e47bc(uVar26,0,0);
            auVar53._8_8_ = uVar43;
            auVar53._0_8_ = plVar25;
            puVar49 = &UNK_0126bd04;
            puVar32 = (undefined8 *)((long)register0x00000008 + -0xd0);
            unaff_x25 = ppppppplVar19;
            pppppppuVar48 = (undefined8 *******)&uStack_80;
          }
        }
        else {
          ppppppplVar19 =
               (long *******)func_0x0134d334(lVar36,&uStack_68,ppppppplVar46,ppppppplVar19,0,0);
          uStack_68 = ppppppplVar19;
          uVar43 = func_0x013e47bc(uVar22,0,0);
          auVar53._8_8_ = uVar43;
          auVar53._0_8_ = auVar55._0_8_;
          puVar49 = &UNK_0126ba08;
          puVar32 = (undefined8 *)((long)register0x00000008 + -0x70);
          ppppppplVar46 = (long *******)(uVar20 & 0xffffffff);
          unaff_x24 = (long *******)(uVar21 & 0xffffffff);
          unaff_x25 = ppppppplVar19;
        }
      }
      else {
        ppppppplVar19 =
             (long *******)
             func_0x0134d334(lVar24,(long)register0x00000008 + -8,uVar43,ppppppplVar46,0,0);
        auVar56._8_8_ = lVar36;
        auVar56._0_8_ = ppppppplVar19;
        uVar43 = func_0x0158041c(unaff_x21,0);
        auVar53._8_8_ = uVar43;
        auVar53._0_8_ = lVar36;
        puVar49 = &UNK_0126b7e8;
        puVar32 = (undefined8 *)((long)register0x00000008 + -0x10);
        pppppppuVar48 = &ppppppuStack0000000000000020;
      }
code_r0x0124e0f4:
      while( true ) {
        lVar36 = auVar53._0_8_;
        *(undefined8 *)((long)puVar32 + -0x60) = unaff_d9;
        *(long *******)((long)puVar32 + -0x58) = unaff_d8;
        *(long ********)((long)puVar32 + -0x50) = unaff_x25;
        *(long ********)((long)puVar32 + -0x40) = unaff_x24;
        *(long ********)((long)puVar32 + -0x38) = unaff_x23;
        *(long ********)((long)puVar32 + -0x30) = ppppppplVar46;
        *(undefined1 (*) [16])((long)puVar32 + -0x28) = auVar56;
        *(long ********)((long)puVar32 + -0x18) = unaff_x21;
        *(undefined8 ********)((long)puVar32 + -0x10) = pppppppuVar48;
        *(undefined **)((long)puVar32 + -8) = puVar49;
        ppppppplVar46 = (long *******)0x3d70000;
        if ((bRam0000000003d7023c & 1) == 0) {
          func_0x010ec578(0x763b);
          bRam0000000003d7023c = 1;
        }
        iVar44 = *(int *)(lVar36 + 0x34);
        *(undefined1 *)(lVar36 + 0x30) = 1;
        *(int *)(lVar36 + 0x34) = iVar44 + 1;
        if (iVar44 == 0) {
          func_0x0124dbb8(lVar36);
        }
        if (*(long *)(lVar36 + 0x20) == 0) {
          puVar49 = &UNK_0124e594;
          auVar50 = func_0x010ec648();
        }
        else {
          ppppppplVar46 = (long *******)func_0x02416858(*(long *)(lVar36 + 0x20),0);
          unaff_x23 = (long *******)&DAT_03dcac18;
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          ppppppplVar19 = (long *******)func_0x01824990(ppppppplVar19,ppppppplVar46,0,_DAT_03e03958)
          ;
          auVar50._8_8_ = ppppppplVar19;
          auVar50._0_8_ = lVar36;
          puVar49 = &UNK_0124e1c8;
        }
        *(long *)((long)puVar32 + -0xa0) = auVar53._8_8_;
        *(long *)((long)puVar32 + -0x90) = lVar36;
        *(long ********)((long)puVar32 + -0x88) = ppppppplVar19;
        *(undefined1 **)((long)puVar32 + -0x80) = (undefined1 *)((long)puVar32 + -0x10);
        *(undefined **)((long)puVar32 + -0x78) = puVar49;
        if ((bRam0000000003d7023d & 1) == 0) {
          func_0x010ec578(0x7652);
          bRam0000000003d7023d = 1;
        }
        uVar26 = func_0x010ec640(_DAT_03dab320);
        func_0x01398318(uVar26,0,0);
        if (uVar26 != 0) break;
        uVar43 = func_0x010ec648();
        *(undefined1 (*) [16])((long)puVar32 + -0xc0) = auVar50;
        *(undefined1 **)((long)puVar32 + -0xb0) = (undefined1 *)((long)puVar32 + -0x80);
        *(undefined **)((long)puVar32 + -0xa8) = &UNK_0124e610;
        if ((bRam0000000003d7023e & 1) == 0) {
          func_0x010ec578(0x768d);
          bRam0000000003d7023e = 1;
        }
        ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03de42d8,_DAT_03db4fb0);
        pppppppuVar48 = *(undefined8 ********)((long)puVar32 + -0xb0);
        puVar49 = *(undefined **)((long)puVar32 + -0xa8);
        auVar53._8_8_ = **(undefined8 **)(_DAT_03dcfed0 + 0xb8);
        auVar53._0_8_ = uVar43;
        unaff_x21 = *(long ********)((long)puVar32 + -0xb8);
        auVar12._8_8_ = 0;
        auVar12._0_8_ = *(ulong *)((long)puVar32 + -0xc0);
        auVar56 = auVar12 << 0x40;
        puVar32 = (undefined8 *)((long)puVar32 + -0xa0);
      }
      *(long *)(uVar26 + 0x20) = auVar50._8_8_;
      *(long *)(uVar26 + 0x28) = auVar50._0_8_;
      return uVar26;
    }
  }
  auVar55 = func_0x010ec648();
  uVar43 = auVar55._0_8_;
  puVar49 = &UNK_013508f8;
  ppppppplVar47 = (long *******)0x3d70000;
  if ((bRam0000000003d70660 & 1) == 0) {
    func_0x010ec578(0xba42);
    bRam0000000003d70660 = 1;
  }
  if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar36 = func_0x0133b538();
  ppppppplVar19 = unaff_x22;
  if (((lVar36 != 0) && (func_0x0134c358(), auVar55._8_8_ != 0)) &&
     (lVar36 = func_0x02c70198(auVar55._8_8_,0), lVar36 != 0)) {
    uVar27 = func_0x02c6f354(lVar36,0);
    lVar36 = func_0x01db9824(uVar27,0);
    auVar9._8_8_ = lVar36;
    auVar9._0_8_ = uVar43;
    auVar8._8_8_ = lVar36;
    auVar8._0_8_ = uVar43;
    auVar7._8_8_ = lVar36;
    auVar7._0_8_ = uVar43;
    auVar6._8_8_ = lVar36;
    auVar6._0_8_ = uVar43;
    auVar5._8_8_ = lVar36;
    auVar5._0_8_ = uVar43;
    auVar4._8_8_ = lVar36;
    auVar4._0_8_ = uVar43;
    if ((lVar36 != 0) &&
       (plVar25 = (long *)func_0x01db9450(lVar36,_DAT_03e00848,0), auVar55 = auVar4,
       plVar25 != (long *)0x0)) {
      uVar27 = (**(code **)(*plVar25 + 0x160))(plVar25,*(undefined8 *)(*plVar25 + 0x168));
      ppppppplVar46 = (long *******)func_0x01db9824(uVar27,0);
      auVar55 = auVar5;
      if (**(long **)(_DAT_03da5f30 + 0xb8) != 0) {
        uVar26 = func_0x013afd2c(**(long **)(_DAT_03da5f30 + 0xb8),lVar36,0);
        if ((uVar26 & 1) == 0) {
          ppppppplVar28 = (long *******)func_0x0124d9f8(0);
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03df6370);
          }
          ppppppplVar29 = (long *******)func_0x014c38d0(_DAT_03dc2048,0);
          ppppppplVar47 = (long *******)func_0x014c38d0(_DAT_03dc2048,0);
          if (((*(byte *)(_DAT_03db6fc0 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03db6fc0 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03db6fc0);
          }
          puVar32 = *(undefined8 **)(_DAT_03db6fc0 + 0xb8);
          ppppppplVar19 = (long *******)puVar32[7];
          if (ppppppplVar19 == (long *******)0x0) {
            if (((*(byte *)(_DAT_03db6fc0 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03db6fc0 + 0xe0) == 0)) {
              func_0x010ec624(_DAT_03db6fc0);
              puVar32 = *(undefined8 **)(_DAT_03db6fc0 + 0xb8);
            }
            uVar43 = *puVar32;
            ppppppplVar19 = (long *******)func_0x010ec640(_DAT_03dfbf40);
            func_0x020ee5ec(ppppppplVar19,uVar43,_DAT_03df0638,0);
            *(long ********)(*(long *)(_DAT_03db6fc0 + 0xb8) + 0x38) = ppppppplVar19;
          }
          if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          ppppppplVar46 = (long *******)func_0x014c38d0(_DAT_03ddbe90,0);
          auVar11._8_8_ = 0;
          auVar11._0_8_ = ppppppplVar29;
          auVar55 = auVar11 << 0x40;
          if (ppppppplVar28 != (long *******)0x0) {
            ppppppplVar35 = (long *******)0x0;
code_r0x01252b38:
            auVar53._8_8_ = ppppppplVar29;
            auVar53._0_8_ = ppppppplVar28;
            ppppppplVar33 = (long *******)0x0;
            *(undefined8 **)((long)register0x00000008 + -0x60) = unaff_x27;
            *(long ********)((long)register0x00000008 + -0x50) = unaff_x26;
            *(long ********)((long)register0x00000008 + -0x48) = unaff_x25;
            *(long ********)((long)register0x00000008 + -0x40) = unaff_x24;
            *(long ********)((long)register0x00000008 + -0x38) = unaff_x23;
            *(long ********)((long)register0x00000008 + -0x30) = unaff_x22;
            *(long ********)((long)register0x00000008 + -0x28) = unaff_x21;
            *(undefined8 *)((long)register0x00000008 + -0x20) = unaff_x20;
            *(undefined **)((long)register0x00000008 + -0x18) = unaff_x19;
            *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
            *(undefined **)((long)register0x00000008 + -8) = puVar49;
            pppppppuVar48 = (undefined8 *******)((long)register0x00000008 + -0x10);
            ppppppplVar17 = ppppppplVar47;
            ppppppplVar45 = ppppppplVar19;
            ppppppplVar42 = ppppppplVar46;
            if ((bRam0000000003d70254 & 1) == 0) {
              func_0x010ec578(0x766e);
              bRam0000000003d70254 = 1;
            }
            uVar26 = func_0x010ec640(_DAT_03d9c9f0);
            auVar56._8_8_ = 0;
            auVar56._0_8_ = uVar26;
            func_0x0139516c(uVar26,0);
            unaff_x25 = ppppppplVar19;
            unaff_x24 = ppppppplVar28;
            if (uVar26 == 0) {
              auVar51 = func_0x010ec648();
              *(long ********)((long)register0x00000008 + -0xa0) = ppppppplVar28;
              *(long ********)((long)register0x00000008 + -0x98) = ppppppplVar47;
              *(long ********)((long)register0x00000008 + -0x90) = ppppppplVar46;
              *(undefined8 *)((long)register0x00000008 + -0x88) = 0;
              *(undefined8 *)((long)register0x00000008 + -0x80) = 0;
              *(long ********)((long)register0x00000008 + -0x78) = ppppppplVar29;
              *(undefined8 ********)((long)register0x00000008 + -0x70) = pppppppuVar48;
              *(undefined **)((long)register0x00000008 + -0x68) = &UNK_01252fd8;
              pppppppuVar48 = (undefined8 *******)((long)register0x00000008 + -0x70);
              ppppppplVar29 = ppppppplVar17;
              if ((bRam0000000003d70255 & 1) == 0) {
                func_0x010ec578(0x7661);
                bRam0000000003d70255 = 1;
              }
              unaff_x21 = (long *******)func_0x010ec640(_DAT_03de3b68);
              func_0x013951ac(unaff_x21,0);
              if (unaff_x21 == (long *******)0x0) {
                puVar49 = &UNK_01253430;
                auVar52 = func_0x010ec648();
                puVar14 = (undefined1 *)((long)register0x00000008 + -0xa0);
                ppppppplVar34 = ppppppplVar35;
                ppppppplVar46 = (long *******)0x0;
                puVar32 = unaff_x27;
code_r0x01253430:
                unaff_x27 = auVar52._8_8_;
                pppppplVar23 = auVar52._0_8_;
                ppppppplVar35 = auVar51._8_8_;
                *(undefined8 **)(puVar14 + -0x60) = unaff_x28;
                *(undefined8 **)(puVar14 + -0x58) = puVar32;
                *(long ********)(puVar14 + -0x50) = unaff_x26;
                *(long ********)(puVar14 + -0x48) = unaff_x25;
                *(long ********)(puVar14 + -0x40) = ppppppplVar28;
                *(long ********)(puVar14 + -0x38) = ppppppplVar47;
                *(long ********)(puVar14 + -0x30) = ppppppplVar35;
                *(long ********)(puVar14 + -0x28) = ppppppplVar17;
                *(long *)(puVar14 + -0x20) = auVar51._0_8_;
                *(long ********)(puVar14 + -0x18) = ppppppplVar46;
                *(undefined8 ********)(puVar14 + -0x10) = pppppppuVar48;
                *(undefined **)(puVar14 + -8) = puVar49;
                pppppppuVar48 = (undefined8 *******)(puVar14 + -0x10);
                uVar26 = in_x7 & 0xffffffff;
                *(int *)(puVar14 + -0x68) = (int)ppppppplVar33;
                *(int *)(puVar14 + -100) = (int)ppppppplVar45;
                unaff_x23 = ppppppplVar29;
                unaff_x26 = ppppppplVar45;
                ppppppplVar46 = ppppppplVar42;
                unaff_x25 = ppppppplVar33;
                ppppppplVar19 = ppppppplVar34;
                if ((bRam0000000003d70256 & 1) == 0) {
                  func_0x010ec578(0x7687);
                  bRam0000000003d70256 = 1;
                  unaff_x26 = ppppppplVar45;
                  unaff_x25 = ppppppplVar33;
                }
                ppppppplVar47 = (long *******)func_0x010ec640(_DAT_03dd2520);
                func_0x01395290(ppppppplVar47,0);
                if (ppppppplVar47 != (long *******)0x0) {
                  ppppppplVar47[2] = (long ******)ppppppplVar29;
                  ppppppplVar47[3] = pppppplVar23;
                  ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03dd85d8,_DAT_03db4fb0);
                  auVar56._8_8_ = pppppplVar23;
                  auVar56._0_8_ = ppppppplVar19;
                  if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                    func_0x010ec624(_DAT_03df6370);
                  }
                  uVar43 = func_0x014c38d0(_DAT_03dd43b8,0);
                  auVar53._8_8_ = uVar43;
                  auVar53._0_8_ = pppppplVar23;
                  puVar49 = &UNK_0125351c;
                  puVar32 = (undefined8 *)(puVar14 + -0xa0);
                  unaff_x21 = (long *******)&DAT_03dd43b8;
                  ppppppplVar46 = ppppppplVar35;
                  unaff_x23 = ppppppplVar42;
                  unaff_x24 = ppppppplVar34;
                  unaff_x25 = ppppppplVar47;
                  goto code_r0x0124e0f4;
                }
                auVar53 = func_0x010ec648();
                auVar56._8_8_ = ppppppplVar19;
                auVar56._0_8_ = auVar53._8_8_;
                unaff_x24 = auVar53._0_8_;
                *(undefined8 **)(puVar14 + -0x100) = unaff_x27;
                *(ulong *)(puVar14 + -0xf0) = uVar26;
                *(undefined8 *)(puVar14 + -0xe8) = 0;
                *(long ********)(puVar14 + -0xe0) = ppppppplVar34;
                *(long ********)(puVar14 + -0xd8) = ppppppplVar42;
                *(long ********)(puVar14 + -0xd0) = ppppppplVar35;
                *(long ********)(puVar14 + -200) = ppppppplVar29;
                *(long *******)(puVar14 + -0xc0) = pppppplVar23;
                *(undefined8 *)(puVar14 + -0xb8) = 0x3d70000;
                *(undefined8 ********)(puVar14 + -0xb0) = pppppppuVar48;
                *(undefined **)(puVar14 + -0xa8) = &UNK_01253c08;
                pppppppuVar48 = (undefined8 *******)(puVar14 + -0xb0);
                ppppppplVar47 = unaff_x23;
                ppppppplVar33 = unaff_x26;
                ppppppplVar34 = unaff_x25;
                ppppppplVar35 = ppppppplVar19;
                if ((bRam0000000003d70257 & 1) == 0) {
                  func_0x010ec578(0x766d);
                  bRam0000000003d70257 = 1;
                }
                unaff_x21 = (long *******)func_0x010ec640(_DAT_03d91c38);
                func_0x013952d0(unaff_x21,0);
                if (unaff_x21 != (long *******)0x0) {
                  unaff_x21[2] = (long ******)unaff_x26;
                  unaff_x21[3] = (long ******)unaff_x25;
                  ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03df7a70,_DAT_03db4fb0);
                  puVar49 = &UNK_01253cb4;
                  puVar32 = (undefined8 *)(puVar14 + -0x100);
                  goto code_r0x0124e0f4;
                }
                auVar54 = func_0x010ec648();
                uVar43 = auVar54._0_8_;
                *(long ********)(puVar14 + -0x140) = unaff_x24;
                *(long ********)(puVar14 + -0x138) = unaff_x23;
                *(long ********)(puVar14 + -0x130) = ppppppplVar46;
                *(long *)(puVar14 + -0x128) = auVar53._8_8_;
                *(long ********)(puVar14 + -0x120) = ppppppplVar19;
                *(undefined8 *)(puVar14 + -0x118) = 0;
                *(undefined8 ********)(puVar14 + -0x110) = pppppppuVar48;
                *(undefined **)(puVar14 + -0x108) = &UNK_01253f84;
                ppppppplVar42 = (long *******)((ulong)ppppppplVar47 & 0xffffffff);
                ppppppplVar18 = ppppppplVar47;
                if ((bRam0000000003d70258 & 1) == 0) {
                  func_0x010ec578(0x766c);
                  bRam0000000003d70258 = 1;
                }
                lVar36 = func_0x010ec640(_DAT_03dd89e0);
                uVar26 = func_0x01395348(lVar36,0);
                ppppppplVar19 = unaff_x23;
                ppppppplVar45 = unaff_x24;
                if (lVar36 != 0) {
                  *(undefined1 (*) [16])(lVar36 + 0x10) = auVar54;
                  if ((int)ppppppplVar47 == 4) {
                    ppppppplVar42 = (long *******)func_0x0124d9f8();
                    if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                      func_0x010ec624(_DAT_03df6370);
                    }
                    ppppppplVar45 = (long *******)&DAT_03da2770;
                    ppppppplVar29 = (long *******)func_0x014c38d0(_DAT_03da2770,0);
                    auVar54._8_8_ = ppppppplVar29;
                    auVar54._0_8_ = uVar43;
                    lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                    if (lVar24 != 0) {
                      ppppppplVar47 = (long *******)func_0x02183048(lVar24,0);
                      auVar3._8_8_ = ppppppplVar29;
                      auVar3._0_8_ = ppppppplVar47;
                      auVar54._0_8_ = ppppppplVar47;
                      ppppppplVar19 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                      ppppppplVar33 = (long *******)0x0;
                      ppppppplVar18 = _DAT_03dfb9d0;
                      func_0x020ee5ec(ppppppplVar19,lVar36);
                      lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                      if (lVar24 != 0) {
                        ppppppplVar46 = (long *******)func_0x02183048(lVar24,0);
                        ppppppplVar28 = ppppppplVar42;
                        auVar54 = auVar3;
                        goto joined_r0x01254150;
                      }
                    }
                  }
                  else {
                    if ((int)ppppppplVar47 != 1) {
                      return uVar26;
                    }
                    ppppppplVar42 = (long *******)func_0x0124d9f8();
                    if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                      func_0x010ec624(_DAT_03df6370);
                    }
                    ppppppplVar45 = (long *******)&DAT_03da2770;
                    ppppppplVar29 = (long *******)func_0x014c38d0(_DAT_03da2770,0);
                    auVar54._8_8_ = ppppppplVar29;
                    auVar54._0_8_ = uVar43;
                    lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                    if (lVar24 != 0) {
                      ppppppplVar47 = (long *******)func_0x02183048(lVar24,0);
                      auVar54._0_8_ = ppppppplVar47;
                      ppppppplVar19 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                      ppppppplVar33 = (long *******)0x0;
                      ppppppplVar18 = _DAT_03d96278;
                      func_0x020ee5ec(ppppppplVar19,lVar36);
                      ppppppplVar46 = (long *******)func_0x014c38d0(_DAT_03da2770,0);
                      ppppppplVar28 = ppppppplVar42;
joined_r0x01254150:
                      ppppppplVar45 = (long *******)&DAT_03da2770;
                      ppppppplVar42 = (long *******)0x0;
                      if (ppppppplVar28 != (long *******)0x0) goto code_r0x01254154;
                    }
                  }
                }
                ppppppplVar46 = (long *******)func_0x010ec648();
                *(long *******)(puVar14 + -400) = unaff_d8;
                *(long ********)(puVar14 + -0x180) = ppppppplVar45;
                *(long ********)(puVar14 + -0x178) = ppppppplVar19;
                *(undefined1 (*) [16])(puVar14 + -0x170) = auVar54;
                *(long ********)(puVar14 + -0x160) = ppppppplVar42;
                *(long *)(puVar14 + -0x158) = lVar36;
                *(undefined1 **)(puVar14 + -0x150) = puVar14 + -0x110;
                *(undefined **)(puVar14 + -0x148) = &UNK_01254198;
                pppppppuVar48 = (undefined8 *******)(puVar14 + -0x150);
                uVar26 = extraout_x1 & 0xffffffff;
                ppppppplVar28 = ppppppplVar18;
                if ((bRam0000000003d70259 & 1) == 0) {
                  func_0x010ec578(0x766a);
                  bRam0000000003d70259 = 1;
                }
                ppppppplVar17 = (long *******)func_0x010ec640(_DAT_03d9aff0);
                func_0x01395490(ppppppplVar17,0);
                puVar32 = unaff_x27;
                unaff_d8 = extraout_d0;
                if (ppppppplVar17 == (long *******)0x0) {
code_r0x012542e0:
                  auVar56 = func_0x010ec648();
                  *(long ********)(puVar14 + -0x1e0) = ppppppplVar45;
                  *(long ********)(puVar14 + -0x1d8) = ppppppplVar19;
                  *(long ********)(puVar14 + -0x1d0) = ppppppplVar18;
                  *(long ********)(puVar14 + -0x1c8) = ppppppplVar17;
                  *(ulong *)(puVar14 + -0x1c0) = uVar26;
                  *(long ********)(puVar14 + -0x1b8) = ppppppplVar46;
                  *(undefined8 ********)(puVar14 + -0x1b0) = pppppppuVar48;
                  *(undefined **)(puVar14 + -0x1a8) = &UNK_012542e4;
                  ppppppplVar29 = (long *******)(auVar56._8_8_ & 0xffffffff);
                  ppppppplVar47 = (long *******)(auVar56._0_8_ & 0xffffffff);
                  ppppppplVar42 = ppppppplVar28;
                  if ((bRam0000000003d7025a & 1) == 0) {
                    func_0x010ec578(0x766b);
                    bRam0000000003d7025a = 1;
                  }
                  lVar36 = func_0x010ec640(_DAT_03d8a348);
                  func_0x01395534(lVar36,0);
                  if (lVar36 != 0) {
                    *(int *)(lVar36 + 0x10) = auVar56._0_4_;
                    *(int *)(lVar36 + 0x14) = auVar56._8_4_;
                    *(long ********)(lVar36 + 0x18) = ppppppplVar28;
                    ppppppplVar28 = (long *******)func_0x0124d9f8();
                    if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                      func_0x010ec624(_DAT_03df6370);
                    }
                    ppppppplVar45 = (long *******)&DAT_03da2770;
                    lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                    if (lVar24 != 0) {
                      ppppppplVar29 = (long *******)func_0x02183048(lVar24,0);
                      lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                      if (lVar24 != 0) {
                        ppppppplVar47 = (long *******)func_0x02183048(lVar24,0);
                        ppppppplVar19 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                        ppppppplVar33 = (long *******)0x0;
                        ppppppplVar42 = _DAT_03e06308;
                        func_0x020ee5ec(ppppppplVar19,lVar36);
                        lVar24 = func_0x014c38d0(_DAT_03da2770,0);
                        if ((lVar24 != 0) &&
                           (ppppppplVar46 = (long *******)func_0x02183048(lVar24,0),
                           ppppppplVar28 != (long *******)0x0)) {
                          unaff_x29 = *(undefined8 *)(puVar14 + -0x1b0);
                          puVar49 = *(undefined **)(puVar14 + -0x1a8);
                          unaff_x20 = *(undefined8 *)(puVar14 + -0x1c0);
                          unaff_x19 = *(undefined **)(puVar14 + -0x1b8);
                          unaff_x22 = *(long ********)(puVar14 + -0x1d0);
                          unaff_x21 = *(long ********)(puVar14 + -0x1c8);
                          register0x00000008 = (BADSPACEBASE *)(puVar14 + -0x1a0);
                          unaff_x24 = *(long ********)(puVar14 + -0x1e0);
                          unaff_x23 = *(long ********)(puVar14 + -0x1d8);
                          goto code_r0x01252b38;
                        }
                      }
                    }
                  }
                  auVar56 = func_0x010ec648();
                  ppppppplVar17 = auVar56._8_8_;
                  *(long ********)(puVar14 + -0x230) = unaff_x26;
                  *(long ********)(puVar14 + -0x228) = unaff_x25;
                  *(long ********)(puVar14 + -0x220) = ppppppplVar45;
                  *(long ********)(puVar14 + -0x218) = ppppppplVar19;
                  *(long ********)(puVar14 + -0x210) = ppppppplVar47;
                  *(long ********)(puVar14 + -0x208) = ppppppplVar29;
                  *(long *)(puVar14 + -0x200) = lVar36;
                  *(long ********)(puVar14 + -0x1f8) = ppppppplVar28;
                  *(undefined1 **)(puVar14 + -0x1f0) = puVar14 + -0x1b0;
                  *(undefined **)(puVar14 + -0x1e8) = &UNK_0125443c;
                  pppppppuVar48 = (undefined8 *******)(puVar14 + -0x1f0);
                  unaff_x25 = (long *******)((ulong)ppppppplVar35 & 0xffffffff);
                  ppppppplVar45 = (long *******)(auVar56._0_8_ & 0xffffffff);
                  auVar51._8_8_ = ppppppplVar45;
                  auVar51._0_8_ = ppppppplVar42;
                  unaff_x21 = ppppppplVar42;
                  if ((bRam0000000003d7025b & 1) == 0) {
                    func_0x010ec578(0x7669);
                    bRam0000000003d7025b = 1;
                  }
                  unaff_x23 = (long *******)func_0x010ec640(_DAT_03d9a400);
                  uVar26 = func_0x013955d4(unaff_x23,0);
                  unaff_x24 = (long *******)((ulong)ppppppplVar33 & 0xffffffff);
                  if (unaff_x23 == (long *******)0x0) {
code_r0x012545f8:
                    auVar56 = func_0x010ec648();
                    *(long ********)(puVar14 + -0x270) = ppppppplVar45;
                    *(long ********)(puVar14 + -0x268) = ppppppplVar17;
                    *(long ********)(puVar14 + -0x260) = ppppppplVar42;
                    *(long ********)(puVar14 + -600) = ppppppplVar34;
                    *(undefined8 ********)(puVar14 + -0x250) = pppppppuVar48;
                    *(undefined **)(puVar14 + -0x248) = &UNK_012545fc;
                    pppppppuVar48 = (undefined8 *******)(puVar14 + -0x250);
                    ppppppplVar46 = (long *******)0x3d70000;
                    ppppppplVar47 = unaff_x21;
                    if ((bRam0000000003d7025c & 1) == 0) {
                      func_0x010ec578(0x76b8);
                      bRam0000000003d7025c = 1;
                    }
                    *(undefined8 *)(puVar14 + -0x278) = 0;
                    if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
                      func_0x010ec624();
                    }
                    lVar36 = func_0x0133b538(0);
                    if (lVar36 == 0) {
                      auVar55 = func_0x010ec648();
                      ppppppplVar28 = auVar55._0_8_;
                      *(undefined8 *)(puVar14 + -0x2b0) = 0x3d70000;
                      *(undefined1 (*) [16])(puVar14 + -0x2a8) = auVar56;
                      *(long ********)(puVar14 + -0x298) = unaff_x21;
                      *(undefined8 ********)(puVar14 + -0x290) = pppppppuVar48;
                      *(undefined **)(puVar14 + -0x288) = &UNK_01254714;
                      pppppppuVar48 = (undefined8 *******)(puVar14 + -0x290);
                      uVar26 = auVar55._8_8_ & 0xffffffff;
                      auVar56._8_8_ = uVar26;
                      auVar56._0_8_ = (ulong)ppppppplVar47 & 0xffffffff;
                      if ((bRam0000000003d7025d & 1) == 0) {
                        func_0x010ec578(0x76a7);
                        bRam0000000003d7025d = 1;
                      }
                      ppppppplVar46 = (long *******)func_0x0182593c(_DAT_03d9ad70,_DAT_03db4fb0);
                      if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                         (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                        func_0x010ec624(_DAT_03df6370);
                      }
                      lVar36 = func_0x014c38d0(_DAT_03df36b8,0);
                      if (lVar36 == 0) {
                        unaff_x21 = (long *******)func_0x010ec648();
                        *(ulong *)(puVar14 + -0x2d0) = uVar26;
                        *(long ********)(puVar14 + -0x2c8) = ppppppplVar28;
                        *(undefined8 ********)(puVar14 + -0x2c0) = pppppppuVar48;
                        *(undefined **)(puVar14 + -0x2b8) = &UNK_0125484c;
                        pppppppuVar48 = (undefined8 *******)(puVar14 + -0x2c0);
                        if ((bRam0000000003d7025e & 1) == 0) {
                          func_0x010ec578(0x76a8);
                          bRam0000000003d7025e = 1;
                        }
                        ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03de9798,_DAT_03db4fb0);
                        auVar56._8_8_ = ppppppplVar19;
                        if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                           (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                          func_0x010ec624(_DAT_03df6370);
                        }
                        uVar43 = func_0x014c38d0(_DAT_03df36b8,0);
                        auVar53._8_8_ = uVar43;
                        auVar53._0_8_ = unaff_x21;
                        puVar49 = &UNK_012548e8;
                        puVar32 = (undefined8 *)(puVar14 + -0x2d0);
                      }
                      else {
                        uVar43 = func_0x02183048(lVar36,0);
                        auVar53._8_8_ = uVar43;
                        auVar53._0_8_ = ppppppplVar28;
                        puVar49 = &UNK_012547c8;
                        puVar32 = (undefined8 *)(puVar14 + -0x2b0);
                        ppppppplVar19 = ppppppplVar46;
                        unaff_x21 = ppppppplVar28;
                      }
                    }
                    else {
                      ppppppplVar19 =
                           (long *******)
                           func_0x0134d334(lVar36,puVar14 + -0x278,_DAT_03dd5230,_DAT_03def2a0,0,0);
                      *(long ********)(puVar14 + -0x278) = ppppppplVar19;
                      puVar49 = &UNK_012546ac;
                      puVar32 = (undefined8 *)(puVar14 + -0x280);
                      auVar53 = auVar56;
                    }
                    goto code_r0x0124e0f4;
                  }
                  *(int *)(unaff_x23 + 2) = (int)ppppppplVar35;
                  if ((int)ppppppplVar33 == 3) {
                    ppppppplVar46 = (long *******)func_0x0124d9f8();
                    unaff_x26 = (long *******)&DAT_03e02020;
                    if (((*(byte *)(_DAT_03e02020 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03e02020 + 0xe0) == 0)) {
                      func_0x010ec624(_DAT_03e02020);
                    }
                    puVar38 = *(undefined8 **)(_DAT_03e02020 + 0xb8);
                    ppppppplVar29 = (long *******)puVar38[1];
                    if (ppppppplVar29 == (long *******)0x0) {
                      if (((*(byte *)(_DAT_03e02020 + 0x12f) >> 1 & 1) != 0) &&
                         (*(int *)(_DAT_03e02020 + 0xe0) == 0)) {
                        func_0x010ec624(_DAT_03e02020);
                        puVar38 = *(undefined8 **)(_DAT_03e02020 + 0xb8);
                      }
                      unaff_x25 = (long *******)*puVar38;
                      ppppppplVar29 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                      unaff_x21 = _DAT_03da6cf8;
                      func_0x020ee5ec(ppppppplVar29,unaff_x25,_DAT_03da6cf8,0);
                      *(long ********)(*(long *)(_DAT_03e02020 + 0xb8) + 8) = ppppppplVar29;
                    }
                    unaff_x23 = (long *******)0x0;
                    unaff_x24 = ppppppplVar29;
                    if (ppppppplVar46 == (long *******)0x0) goto code_r0x012545f8;
                    ppppppplVar33 = (long *******)0x3;
                    in_x7 = 0xffffffff;
                    ppppppplVar47 = ppppppplVar46;
                    ppppppplVar28 = ppppppplVar29;
                  }
                  else {
                    if ((int)ppppppplVar33 != 2) {
                      return uVar26;
                    }
                    ppppppplVar46 = (long *******)func_0x0124d9f8();
                    ppppppplVar29 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                    unaff_x21 = _DAT_03d98e30;
                    func_0x020ee5ec(ppppppplVar29,unaff_x23,_DAT_03d98e30,0);
                    unaff_x24 = (long *******)0x0;
                    unaff_x25 = ppppppplVar29;
                    if (ppppppplVar46 == (long *******)0x0) goto code_r0x012545f8;
                    in_x7 = (ulong)*(uint *)(unaff_x23 + 2);
                    ppppppplVar33 = (long *******)0x2;
                    ppppppplVar47 = unaff_x23;
                    ppppppplVar28 = ppppppplVar46;
                  }
                  auVar52._8_8_ = ppppppplVar17;
                  auVar52._0_8_ = ppppppplVar46;
                  puVar49 = &UNK_012545dc;
                  puVar14 = puVar14 + -0x240;
                  ppppppplVar46 = ppppppplVar34;
                }
                else {
                  ppppppplVar17[2] = extraout_d0;
                  ppppppplVar17[3] = (long ******)ppppppplVar18;
                  *(int *)(ppppppplVar17 + 4) = (int)extraout_x1;
                  lVar36 = func_0x0124d9f8();
                  if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                    func_0x010ec624(_DAT_03df6370);
                  }
                  ppppppplVar18 = (long *******)func_0x014c38d0(_DAT_03d9fc58,0);
                  auVar52._8_8_ = ppppppplVar18;
                  auVar52._0_8_ = lVar36;
                  auVar51._8_8_ = ppppppplVar18;
                  auVar51._0_8_ = lVar36;
                  ppppppplVar29 = (long *******)func_0x010ec640(_DAT_03dfbf40);
                  ppppppplVar33 = (long *******)0x0;
                  ppppppplVar28 = _DAT_03df4a58;
                  func_0x020ee5ec(ppppppplVar29,ppppppplVar17);
                  ppppppplVar45 = (long *******)(ulong)*(uint *)(ppppppplVar17 + 4);
                  ppppppplVar42 = (long *******)func_0x012cc438(ppppppplVar17[2],1,0);
                  uVar26 = 0;
                  ppppppplVar19 = ppppppplVar29;
                  if (lVar36 == 0) goto code_r0x012542e0;
                  ppppppplVar33 = (long *******)0x5;
                  in_x7 = 0xffffffff;
                  puVar49 = &UNK_012542c4;
                  puVar14 = puVar14 + -0x1a0;
                  ppppppplVar34 = ppppppplVar46;
                  ppppppplVar47 = ppppppplVar29;
                  ppppppplVar28 = ppppppplVar45;
                }
                goto code_r0x01253430;
              }
              unaff_x21[3] = (long ******)auVar51._8_8_;
              unaff_x21[4] = (long ******)ppppppplVar17;
              ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03d86658,_DAT_03db4fb0);
              auVar56._8_8_ = auVar51._0_8_;
              auVar56._0_8_ = ppppppplVar19;
              if (((*(byte *)(_DAT_03df6370 + 0x12f) >> 1 & 1) != 0) &&
                 (*(int *)(_DAT_03df6370 + 0xe0) == 0)) {
                func_0x010ec624(_DAT_03df6370);
              }
              uVar43 = func_0x014c38d0(_DAT_03dafe00,0);
              auVar53._8_8_ = uVar43;
              auVar53._0_8_ = auVar51._0_8_;
              puVar49 = &UNK_012530a8;
              puVar32 = (undefined8 *)((long)register0x00000008 + -0xa0);
              ppppppplVar46 = auVar51._8_8_;
              unaff_x23 = (long *******)&DAT_03df6370;
            }
            else {
              *(long ********)(uVar26 + 0x10) = ppppppplVar19;
              *(long ********)(uVar26 + 0x18) = ppppppplVar28;
              ppppppplVar19 = (long *******)func_0x0182593c(_DAT_03df7a70,_DAT_03db4fb0);
              puVar49 = &UNK_01252be0;
              puVar32 = (undefined8 *)((long)register0x00000008 + -0x60);
              unaff_x21 = ppppppplVar29;
              unaff_x23 = ppppppplVar47;
            }
            goto code_r0x0124e0f4;
          }
        }
        else {
          plVar25 = (long *)func_0x01db9450(lVar36,_DAT_03de0f78,0);
          ppppppplVar47 = ppppppplVar46;
          auVar55 = auVar6;
          if (plVar25 != (long *)0x0) {
            ppppppplVar19 =
                 (long *******)
                 (**(code **)(*plVar25 + 0x210))
                           (plVar25,_DAT_03db6480,*(undefined8 *)(*plVar25 + 0x218));
            if (((*(byte *)(_DAT_03d92c60 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03d92c60 + 0xe0) == 0)) {
              func_0x010ec624(_DAT_03d92c60);
            }
            uVar26 = func_0x01dbeb90(ppppppplVar19,0);
            auVar55 = auVar7;
            if (ppppppplVar46 != (long *******)0x0) {
              ppppppplVar19 = (long *******)(uVar26 & 0xffffffff);
              uVar27 = func_0x01db9450(ppppppplVar46,_DAT_03dd90d0,0);
              uVar26 = func_0x01dbeb90(uVar27,0);
              ppppppplVar47 = (long *******)(uVar26 & 0xffffffff);
              plVar25 = (long *)func_0x01db9450(lVar36,_DAT_03dce920,0);
              auVar55 = auVar8;
              if (plVar25 != (long *)0x0) {
                uVar27 = (**(code **)(*plVar25 + 0x210))
                                   (plVar25,_DAT_03db6480,*(undefined8 *)(*plVar25 + 0x218));
                uVar26 = func_0x01dbeb90(uVar27,0);
                auVar55 = auVar9;
                if (**(long **)(_DAT_03da5f30 + 0xb8) != 0) {
                  uVar26 = uVar26 & 0xffffffff;
                  func_0x013b2d18(**(long **)(_DAT_03da5f30 + 0xb8),ppppppplVar19,0);
                  func_0x0134421c(uVar43);
                  auVar10._8_8_ = uVar26;
                  auVar10._0_8_ = &DAT_03dc0ee8;
                  auVar55._8_8_ = uVar26;
                  auVar55._0_8_ = &DAT_03dc0ee8;
                  if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
                     (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
                    func_0x010ec624();
                  }
                  lVar36 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
                  if ((lVar36 != 0) &&
                     (lVar36 = *(long *)(lVar36 + 0x3a0), auVar55 = auVar10, lVar36 != 0)) {
                    func_0x017897dc(lVar36,ppppppplVar47,0);
                    if (((*(byte *)(_DAT_03dd0a30 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03dd0a30 + 0xe0) == 0)) {
                      func_0x010ec624();
                    }
                    func_0x0184bae8(*(undefined4 *)(*(long *)(_DAT_03dd0a30 + 0xb8) + 0x1c),1,0,0);
                    if (((*(byte *)(_DAT_03ddc0a0 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03ddc0a0 + 0xe0) == 0)) {
                      func_0x010ec624();
                    }
                    func_0x016ab864(_DAT_03daa300,uVar26,0);
                    uVar43 = **(undefined8 **)(_DAT_03ddfdc0 + 0xb8);
                    auVar55._8_8_ = &DAT_03ddfdc0;
                    auVar55._0_8_ = uVar43;
                    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
                       (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
                      func_0x010ec624();
                    }
                    uVar26 = func_0x025dc104(uVar43,0,0);
                    if ((uVar26 & 1) == 0) {
                      return uVar26;
                    }
                    if (**(long **)(_DAT_03ddfdc0 + 0xb8) != 0) {
                      *(undefined1 *)(**(long **)(_DAT_03ddfdc0 + 0xb8) + 0x9fc) = 1;
                      return uVar26;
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
  plVar25 = auVar55._8_8_;
  func_0x010ec648();
  pppppplVar23 = (long ******)0x3d70000;
  uStack_80 = ppppppplVar19;
  uStack_78 = ppppppplVar47;
  uStack_68 = (long *******)auVar55._0_8_;
  if ((bRam0000000003d70661 & 1) == 0) {
    func_0x010ec578(0xba3f);
    bRam0000000003d70661 = 1;
  }
  ppppppplStack_c8 = (long *******)0x0;
  ppppppplStack_b8 = (long *******)0x0;
  ppppppplStack_c0 = (undefined8 *******)0x0;
  if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar36 = func_0x0133b538();
  if (lVar36 != 0) {
    pppppplVar23 = *(long *******)(lVar36 + 0x208);
    lVar36 = func_0x01d91a64(*(undefined8 *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10),_DAT_03dda918);
    if (lVar36 != 0) {
      func_0x02a560ac(&plStack_f0,lVar36,_DAT_03df2188);
      ppppppplVar19 = (long *******)&DAT_03dc4c68;
      ppppppplStack_c8 = ppppppplStack_e8;
      ppppppplStack_b8 = (long *******)uStack_d8;
      ppppppplStack_c0 = pppppppuStack_e0;
      ppppppplStack_100 = (long *******)&ppppppplStack_110;
      while (uVar26 = func_0x01aa8dd8((long)register0x00000008 + -0xd0,_DAT_03dc4c68),
            ppppppplVar46 = ppppppplStack_c0, (uVar26 & 1) != 0) {
        plVar25 = (long *)((ulong)ppppppplStack_c0 & 0xffffffff);
        if ((((int)ppppppplStack_c0 != 0) && ((int)ppppppplStack_c0 != 8)) &&
           ((int)ppppppplStack_c0 != 0x65)) {
          if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          lVar36 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
          if (lVar36 == 0) goto code_r0x013514dc;
          func_0x0285d354(lVar36,(ulong)ppppppplVar46 & 0xffffffff,_DAT_03d8da50);
        }
      }
      ppppppplStack_110 = (long *******)CONCAT44(ppppppplStack_110._4_4_,0x6e);
      func_0x01aa8dd4((long)register0x00000008 + -0xd0,_DAT_03e02018);
      if ((pppppplVar23 != (long ******)0x0) &&
         (lVar36 = func_0x02416858(pppppplVar23,0), lVar36 != 0)) {
        pppppplVar23 = (long ******)func_0x02bfbe98(lVar36,0);
        if (pppppplVar23 != (long ******)0x0) {
          uStack_f8 = CONCAT44(0xffffffff,(undefined4)uStack_f8);
code_r0x01350f28:
          ppppppplVar19 = (long *******)&DAT_03dbb330;
          ppppplVar37 = *pppppplVar23;
          if ((ulong)*(ushort *)((long)ppppplVar37 + 0x126) != 0) {
            uVar26 = 0;
            pppplVar39 = ppppplVar37[0x16] + 1;
            do {
              if (pppplVar39[-1] == _DAT_03dba668) {
                ppppplVar37 = ppppplVar37 + (ulong)*(uint *)pppplVar39 * 2 + 0x26;
                goto code_r0x01350f7c;
              }
              uVar26 = uVar26 + 1;
              pppplVar39 = pppplVar39 + 2;
            } while (uVar26 < *(ushort *)((long)ppppplVar37 + 0x126));
          }
          ppppplVar37 = (long *****)func_0x0109c4b4(pppppplVar23,_DAT_03dba668,0);
code_r0x01350f7c:
          uVar26 = (*(code *)*ppppplVar37)(pppppplVar23,ppppplVar37[1]);
          if ((uVar26 & 1) == 0) {
            plVar25 = (long *)0x0;
            *(undefined4 *)((long)ppppppplStack_100 + (long)(uStack_f8._4_4_ + 1) * 4) = 0x1a2;
            goto code_r0x0135142c;
          }
          ppppplVar37 = *pppppplVar23;
          if ((ulong)*(ushort *)((long)ppppplVar37 + 0x126) != 0) {
            uVar26 = 0;
            pppplVar39 = ppppplVar37[0x16] + 1;
            do {
              if (pppplVar39[-1] == _DAT_03dba668) {
                ppppplVar37 = ppppplVar37 + (ulong)(*(int *)pppplVar39 + 1) * 2 + 0x26;
                goto code_r0x01350fe4;
              }
              uVar26 = uVar26 + 1;
              pppplVar39 = pppplVar39 + 2;
            } while (uVar26 < *(ushort *)((long)ppppplVar37 + 0x126));
          }
          ppppplVar37 = (long *****)func_0x0109c4b4(pppppplVar23,_DAT_03dba668,1);
code_r0x01350fe4:
          plVar25 = (long *)(*(code *)*ppppplVar37)(pppppplVar23,ppppplVar37[1]);
          if (plVar25 == (long *)0x0) {
code_r0x013514d4:
            func_0x010ec648();
code_r0x013514d8:
            func_0x010ec648();
code_r0x013514dc:
            func_0x010ec648();
          }
          else {
            if ((*(byte *)(*plVar25 + 0x128) < *(byte *)(_DAT_03dc0348 + 0x25)) ||
               (*(long *****)
                 (*(long *)(*plVar25 + 200) + (ulong)*(byte *)(_DAT_03dc0348 + 0x25) * 8 + -8) !=
                _DAT_03dc0348)) {
              func_0x010ec784(plVar25);
              goto code_r0x013514d4;
            }
            lVar36 = func_0x025d739c(plVar25,0);
            if (lVar36 == 0) goto code_r0x013514d8;
            uVar26 = func_0x02181c28(lVar36,_DAT_03de5e50,0);
            if ((uVar26 & 1) != 0) goto code_r0x01351064;
            lVar36 = func_0x025d739c(plVar25,0);
            if (lVar36 != 0) goto code_r0x01351054;
          }
          func_0x010ec648();
          goto code_r0x013514e4;
        }
        goto code_r0x013514f4;
      }
    }
  }
code_r0x013514e4:
  func_0x010ec648();
code_r0x013514e8:
  func_0x010ec614(ppppppplVar19,0);
code_r0x013514f4:
  auVar56 = func_0x010ec648();
  do {
    if (auVar56._8_4_ != 1) {
      uStack_140 = func_0x00e8b210(auVar56._0_8_);
      ppppppplStack_118 = (long *******)&UNK_013515d0;
      plStack_130 = plVar25;
      ppppppplStack_128 = (long *******)pppppplVar23;
      ppppppplStack_120 = (long *******)((long)register0x00000008 + -0x60);
      if ((bRam0000000003d70662 & 1) == 0) {
        func_0x010ec578(0xba56);
        bRam0000000003d70662 = 1;
      }
      uStack_170 = 0;
      uStack_148 = 0;
      uStack_150 = 0;
      uStack_138 = 0;
      uStack_158 = 0;
      uStack_160 = 0;
      uStack_180 = 0;
      uStack_178 = 0;
      if (((*(byte *)(_DAT_03dff180 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dff180 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      func_0x024d1d64(&uStack_198,_DAT_03dfc0f0);
      uStack_160 = CONCAT44(uStack_160._4_4_,0xffffffff);
      uStack_148 = uStack_188;
      uStack_150 = uStack_190;
      uStack_158 = uStack_198;
      uStack_170 = uStack_188;
      uStack_178 = uStack_190;
      uStack_180 = uStack_198;
      func_0x01d526dc(&uStack_180,&uStack_160,_DAT_03dcfb58);
      uVar26 = func_0x024d1d78(&uStack_158,_DAT_03df5418);
      return uVar26;
    }
    puVar32 = (undefined8 *)func_0x00e8b870(auVar56._0_8_);
    plVar25 = (long *)*puVar32;
    func_0x00e8b2c0();
code_r0x0135142c:
    pppppplVar31 = (long ******)func_0x010ec630(pppppplVar23,_DAT_03d8c438);
    uVar26 = 0;
    if (pppppplVar31 != (long ******)0x0) {
      ppppplVar37 = *pppppplVar31;
      if ((ulong)*(ushort *)((long)ppppplVar37 + 0x126) != 0) {
        uVar26 = 0;
        pppplVar39 = ppppplVar37[0x16] + 1;
        do {
          if (pppplVar39[-1] == _DAT_03d8c438) {
            ppppplVar37 = ppppplVar37 + (ulong)*(uint *)pppplVar39 * 2 + 0x26;
            goto code_r0x0135149c;
          }
          uVar26 = uVar26 + 1;
          pppplVar39 = pppplVar39 + 2;
        } while (uVar26 < *(ushort *)((long)ppppplVar37 + 0x126));
      }
      ppppplVar37 = (long *****)func_0x0109c4b4(pppppplVar31,_DAT_03d8c438,0);
code_r0x0135149c:
      uVar26 = (*(code *)*ppppplVar37)(pppppplVar31,ppppplVar37[1]);
      pppppplVar23 = pppppplVar31;
    }
    if (plVar25 == (long *)0x0) {
      return uVar26;
    }
    auVar56 = func_0x010ec614(plVar25,0);
  } while( true );
code_r0x01345310:
  uVar13 = uStack_80._4_4_;
  unaff_x25 = (long *******)(ulong)uStack_80._4_4_;
  if (unaff_x19[0x254] != '\0') {
    unaff_x19[0x254] = 0;
    if ((*(long *)(unaff_x19 + 0x210) == 0) ||
       (lVar36 = func_0x0240d68c(*(long *)(unaff_x19 + 0x210),0), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02bf9e04(*(undefined4 *)(unaff_x19 + 0x218),lVar36,0);
    if ((*(long *)(unaff_x19 + 0x210) == 0) ||
       (lVar36 = func_0x0240d68c(*(long *)(unaff_x19 + 0x210),0), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02bfa8e0(*(undefined4 *)(unaff_x19 + 0x224),lVar36,0);
    if ((*(long *)(unaff_x19 + 0x210) == 0) ||
       (lVar36 = func_0x0240d68c(*(long *)(unaff_x19 + 0x210),0), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02bfa090(*(undefined4 *)(unaff_x19 + 0x230),lVar36,0);
    if ((*(long *)(unaff_x19 + 0x1f0) == 0) ||
       (lVar36 = func_0x02416858(*(long *)(unaff_x19 + 0x1f0),0), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02bf9e04(*(undefined4 *)(unaff_x19 + 0x1f8),lVar36,0);
    if ((*(long *)(unaff_x19 + 0x240) == 0) ||
       (lVar36 = func_0x02416858(*(long *)(unaff_x19 + 0x240),0), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02bf9e04(*(undefined4 *)(unaff_x19 + 0x248),lVar36,0);
    if (*(long *)(unaff_x19 + 0x210) == 0) goto code_r0x01345a70;
    func_0x02cbad00(*(long *)(unaff_x19 + 0x210),2,0);
    if ((*(long *)(unaff_x19 + 0x1f0) == 0) ||
       (lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02cbad00(lVar36,1,0);
    if ((*(long *)(unaff_x19 + 0x240) == 0) ||
       (lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02cbad00(lVar36,1,0);
    if (*(long *)(unaff_x19 + 0x210) == 0) goto code_r0x01345a70;
    func_0x02cbaf30(0x3f800000,*(long *)(unaff_x19 + 0x210),0);
    if ((*(long *)(unaff_x19 + 0x1f0) == 0) ||
       (lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02cbaf30(0x3f800000,lVar36,0);
    if ((*(long *)(unaff_x19 + 0x240) == 0) ||
       (lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30), lVar36 == 0))
    goto code_r0x01345a70;
    func_0x02cbaf30(0x3f800000,lVar36,0);
    lVar36 = *(long *)(unaff_x19 + 0x210);
    if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d8c458 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    lVar24 = func_0x0118d760(_DAT_03dcf698);
    if ((lVar24 == 0) || (uVar43 = func_0x019fb4e4(lVar24,0), lVar36 == 0)) goto code_r0x01345a70;
    func_0x02cbb310(lVar36,uVar43,0);
    if (*(long *)(unaff_x19 + 0x1f0) == 0) goto code_r0x01345a70;
    lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x1f0),_DAT_03d96d30);
    lVar24 = func_0x0118d760(_DAT_03dcf698);
    if ((lVar24 == 0) || (uVar43 = func_0x019fb4e4(lVar24,0), lVar36 == 0)) goto code_r0x01345a70;
    func_0x02cbb310(lVar36,uVar43,0);
    if (*(long *)(unaff_x19 + 0x240) == 0) goto code_r0x01345a70;
    lVar36 = func_0x01824308(*(long *)(unaff_x19 + 0x240),_DAT_03d96d30);
    lVar24 = func_0x0118d760(_DAT_03dcf698);
    if ((lVar24 == 0) || (uVar43 = func_0x019fb4e4(lVar24,0), lVar36 == 0)) goto code_r0x01345a70;
    func_0x02cbb310(lVar36,uVar43,0);
    lVar36 = func_0x0118d760(_DAT_03dcf698);
    if ((lVar36 == 0) || (lVar36 = func_0x019fb4e4(lVar36,0), lVar36 == 0)) goto code_r0x01345a70;
    func_0x02409688(lVar36,1,0);
  }
  unaff_x25 = (long *******)(ulong)uVar13;
  func_0x013463d4(unaff_x19,9);
  func_0x0134e058(unaff_x19,9,in_stack_ffffffffffffffc8,uVar13 & 1);
  if (((*(byte *)(_DAT_03d8c458 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d8c458 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar36 = func_0x0118d760(_DAT_03dcf698);
  if (lVar36 != 0) {
    uVar43 = func_0x019fb74c(lVar36,1,0);
    if (unaff_x19[0x2d0] == '\0') {
      func_0x01347c50(uVar43,9,in_stack_ffffffffffffffc8);
    }
    pppppplVar23 = *unaff_x26;
    if (((*(byte *)((long)pppppplVar23 + 0x12f) >> 1 & 1) != 0) &&
       (*(int *)(pppppplVar23 + 0x1c) == 0)) {
      func_0x010ec624();
      pppppplVar23 = *unaff_x26;
    }
    if (pppppplVar23[0x17][1] != (long ****)0x0) {
      *(undefined4 *)(pppppplVar23[0x17][1] + 3) = 9;
      if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      if (*(char *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 0x16) == '\0') {
        lVar36 = func_0x0133bdf8();
        if (lVar36 == 0) goto code_r0x01345a70;
        uVar26 = func_0x013423ac(lVar36,9);
        if ((uVar26 & 1) != 0) {
          func_0x013424d4(uVar26,9);
        }
      }
      if (unaff_x19[0x2c0] != '\0') {
        uVar43 = func_0x01347a98(unaff_x19);
        func_0x025d8d2c(unaff_x19,uVar43,0);
      }
      unaff_x19[0x2d0] = 0;
      unaff_x19 = &DAT_03df77c0;
      if (((*(byte *)(_DAT_03df77c0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03df77c0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      if (**(long **)(_DAT_03df77c0 + 0xb8) != 0) {
        uVar26 = func_0x01468ba4(**(long **)(_DAT_03df77c0 + 0xb8),9,0);
        return uVar26;
      }
    }
  }
  goto code_r0x01345a70;
code_r0x01254154:
  unaff_x29 = *(undefined8 *)(puVar14 + -0x110);
  puVar49 = *(undefined **)(puVar14 + -0x108);
  unaff_x20 = *(undefined8 *)(puVar14 + -0x120);
  unaff_x19 = *(undefined **)(puVar14 + -0x118);
  unaff_x22 = *(long ********)(puVar14 + -0x130);
  unaff_x21 = *(long ********)(puVar14 + -0x128);
  register0x00000008 = (BADSPACEBASE *)(puVar14 + -0x100);
  unaff_x24 = *(long ********)(puVar14 + -0x140);
  unaff_x23 = *(long ********)(puVar14 + -0x138);
  goto code_r0x01252b38;
code_r0x01351054:
  uVar26 = func_0x02181c28(lVar36,_DAT_03dd9a48,0);
  if ((uVar26 & 1) != 0) {
code_r0x01351064:
    uVar43 = func_0x025d739c(plVar25,0);
    uVar26 = func_0x02176c68(uVar43,_DAT_03daddd8,0);
    if ((uVar26 & 1) != 0) {
      uVar43 = func_0x025d739c(plVar25,0);
      uVar26 = func_0x02176c68(uVar43,_DAT_03da45d0,0);
      if ((uVar26 & 1) != 0) {
        uVar43 = func_0x025d739c(plVar25,0);
        uVar26 = func_0x02176c68(uVar43,_DAT_03dd6a88,0);
        if ((uVar26 & 1) != 0) {
          uVar43 = func_0x025d739c(plVar25,0);
          uVar26 = func_0x02174688(uVar43,_DAT_03dbb330,0);
          if ((uVar26 & 1) != 0) {
            plVar30 = (long *)func_0x02bfbe98(plVar25,0);
            if (plVar30 == (long *)0x0) {
              func_0x010ec648();
              goto code_r0x013514e8;
            }
code_r0x013510e8:
            lVar36 = *plVar30;
            if ((ulong)*(ushort *)(lVar36 + 0x126) != 0) {
              uVar26 = 0;
              puVar41 = (uint *)(*(long *)(lVar36 + 0xb0) + 8);
              do {
                if (*(long ****)(puVar41 + -2) == _DAT_03dba668) {
                  puVar32 = (undefined8 *)(lVar36 + (ulong)*puVar41 * 0x10 + 0x130);
                  goto code_r0x0135113c;
                }
                uVar26 = uVar26 + 1;
                puVar41 = puVar41 + 4;
              } while (uVar26 < *(ushort *)(lVar36 + 0x126));
            }
            puVar32 = (undefined8 *)func_0x0109c4b4(plVar30,_DAT_03dba668,0);
code_r0x0135113c:
            uVar26 = (*(code *)*puVar32)(plVar30,puVar32[1]);
            if ((uVar26 & 1) != 0) {
              lVar36 = *plVar30;
              if ((ulong)*(ushort *)(lVar36 + 0x126) != 0) {
                uVar26 = 0;
                piVar40 = (int *)(*(long *)(lVar36 + 0xb0) + 8);
                do {
                  if (*(long ****)(piVar40 + -2) == _DAT_03dba668) {
                    puVar32 = (undefined8 *)(lVar36 + (ulong)(*piVar40 + 1) * 0x10 + 0x130);
                    goto code_r0x013511a4;
                  }
                  uVar26 = uVar26 + 1;
                  piVar40 = piVar40 + 4;
                } while (uVar26 < *(ushort *)(lVar36 + 0x126));
              }
              puVar32 = (undefined8 *)func_0x0109c4b4(plVar30,_DAT_03dba668,1);
code_r0x013511a4:
              ppppppplVar19 = (long *******)(*(code *)*puVar32)(plVar30,puVar32[1]);
              if (ppppppplVar19 != (long *******)0x0) {
                if ((*(byte *)(_DAT_03dc0348 + 0x25) <= *(byte *)(*ppppppplVar19 + 0x25)) &&
                   ((*ppppppplVar19)[0x19][(ulong)*(byte *)(_DAT_03dc0348 + 0x25) - 1] ==
                    _DAT_03dc0348)) {
                  lVar36 = func_0x025d739c(ppppppplVar19,0);
                  if (lVar36 != 0) {
                    uVar26 = func_0x02181c28(lVar36,_DAT_03de5e50,0);
                    if ((uVar26 & 1) != 0) goto code_r0x01351224;
                    lVar36 = func_0x025d739c(ppppppplVar19,0);
                    if (lVar36 != 0) goto code_r0x01351214;
                    func_0x010ec648();
                    goto code_r0x013514f4;
                  }
                  func_0x010ec648();
                  goto code_r0x013514e8;
                }
                func_0x010ec784(ppppppplVar19);
                goto code_r0x013514e4;
              }
              func_0x010ec648();
              goto code_r0x013514f4;
            }
            iVar44 = uStack_f8._4_4_ + 1;
            uStack_f8 = CONCAT44(iVar44,(undefined4)uStack_f8);
            *(undefined4 *)((long)ppppppplStack_100 + (long)iVar44 * 4) = 0x181;
            plVar30 = (long *)func_0x010ec630(plVar30,_DAT_03d8c438);
            if (plVar30 != (long *)0x0) {
              lVar36 = *plVar30;
              if ((ulong)*(ushort *)(lVar36 + 0x126) != 0) {
                uVar26 = 0;
                puVar41 = (uint *)(*(long *)(lVar36 + 0xb0) + 8);
                do {
                  if (*(long ****)(puVar41 + -2) == _DAT_03d8c438) {
                    puVar32 = (undefined8 *)(lVar36 + (ulong)*puVar41 * 0x10 + 0x130);
                    goto code_r0x013512f8;
                  }
                  uVar26 = uVar26 + 1;
                  puVar41 = puVar41 + 4;
                } while (uVar26 < *(ushort *)(lVar36 + 0x126));
              }
              puVar32 = (undefined8 *)func_0x0109c4b4(plVar30,_DAT_03d8c438,0);
code_r0x013512f8:
              (*(code *)*puVar32)(plVar30,puVar32[1]);
            }
            if (uStack_f8._4_4_ == -1) {
              uStack_f8 = CONCAT44(0xffffffff,(undefined4)uStack_f8);
            }
            else if (*(int *)((long)ppppppplStack_100 + (long)uStack_f8._4_4_ * 4) == 0x181) {
              uStack_f8 = CONCAT44(uStack_f8._4_4_ + (uStack_f8._4_4_ >> 0x1f ^ 0xffffffffU),
                                   (undefined4)uStack_f8);
              goto code_r0x01350f28;
            }
          }
          uVar43 = func_0x0240d6cc(plVar25,0);
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          func_0x025dbd7c(uVar43,0);
        }
      }
    }
  }
  goto code_r0x01350f28;
code_r0x01351214:
  uVar26 = func_0x02181c28(lVar36,_DAT_03dd9a48,0);
  if ((uVar26 & 1) != 0) {
code_r0x01351224:
    uVar43 = func_0x0240d6cc(ppppppplVar19,0);
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    func_0x025dbd7c(uVar43,0);
  }
  goto code_r0x013510e8;
}



// ===== BoardScreen$$InitFeedback @ 0x1350a00 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void BoardScreen__InitFeedback(undefined8 *param_1,undefined8 param_2)

{
  undefined4 uVar1;
  long *plVar2;
  ulong uVar3;
  undefined8 uVar4;
  ulong uVar5;
  long *plVar6;
  undefined8 *puVar7;
  long lVar8;
  int *piVar9;
  uint *puVar10;
  long *unaff_x20;
  long unaff_x21;
  long *unaff_x22;
  long *unaff_x23;
  undefined1 auVar11 [16];
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  long *plStack_e0;
  long *plStack_d8;
  long lStack_d0;
  undefined *puStack_c8;
  undefined4 auStack_c0 [4];
  undefined4 *puStack_b0;
  int iStack_a4;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  ulong uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulong uStack_70;
  undefined8 uStack_68;
  
  plVar2 = (long *)func_0x01db9450(param_2,*param_1);
  if (plVar2 != (long *)0x0) {
    unaff_x22 = (long *)(**(code **)(*plVar2 + 0x210))
                                  (plVar2,_DAT_03db6480,*(undefined8 *)(*plVar2 + 0x218));
    if (((*(byte *)(_DAT_03d92c60 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03d92c60 + 0xe0) == 0))
    {
      func_0x010ec624(_DAT_03d92c60);
    }
    uVar3 = func_0x01dbeb90(unaff_x22,0);
    if (unaff_x21 != 0) {
      unaff_x22 = (long *)(uVar3 & 0xffffffff);
      uVar4 = func_0x01db9450();
      uVar1 = func_0x01dbeb90(uVar4,0);
      plVar2 = (long *)func_0x01db9450();
      if (plVar2 != (long *)0x0) {
        uVar4 = (**(code **)(*plVar2 + 0x210))
                          (plVar2,_DAT_03db6480,*(undefined8 *)(*plVar2 + 0x218));
        uVar3 = func_0x01dbeb90(uVar4,0);
        if (**(long **)(*unaff_x23 + 0xb8) != 0) {
          unaff_x20 = (long *)(uVar3 & 0xffffffff);
          func_0x013b2d18(**(long **)(*unaff_x23 + 0xb8),unaff_x22,0);
          func_0x0134421c();
          if (((*(byte *)(_DAT_03dc0ee8 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dc0ee8 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          lVar8 = *(long *)(*(long *)(_DAT_03dc0ee8 + 0xb8) + 8);
          if ((lVar8 != 0) && (lVar8 = *(long *)(lVar8 + 0x3a0), lVar8 != 0)) {
            func_0x017897dc(lVar8,uVar1,0);
            if (((*(byte *)(_DAT_03dd0a30 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03dd0a30 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            func_0x0184bae8(*(undefined4 *)(*(long *)(_DAT_03dd0a30 + 0xb8) + 0x1c),1,0,0);
            if (((*(byte *)(_DAT_03ddc0a0 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03ddc0a0 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            func_0x016ab864(_DAT_03daa300,unaff_x20,0);
            unaff_x20 = (long *)&DAT_03ddfdc0;
            uVar4 = **(undefined8 **)(_DAT_03ddfdc0 + 0xb8);
            if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            uVar3 = func_0x025dc104(uVar4,0,0);
            if ((uVar3 & 1) == 0) {
              return;
            }
            if (**(long **)(_DAT_03ddfdc0 + 0xb8) != 0) {
              *(undefined1 *)(**(long **)(_DAT_03ddfdc0 + 0xb8) + 0x9fc) = 1;
              return;
            }
          }
        }
      }
    }
  }
  func_0x010ec648();
  plVar2 = (long *)0x3d70000;
  if ((bRam0000000003d70661 & 1) == 0) {
    func_0x010ec578(0xba3f);
    bRam0000000003d70661 = 1;
  }
  uStack_78 = 0;
  uStack_80 = 0;
  uStack_68 = 0;
  uStack_70 = 0;
  if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar8 = func_0x0133b538();
  if (lVar8 != 0) {
    plVar2 = *(long **)(lVar8 + 0x208);
    lVar8 = func_0x01d91a64(*(undefined8 *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10),_DAT_03dda918);
    if (lVar8 != 0) {
      func_0x02a560ac(&uStack_a0,lVar8,_DAT_03df2188);
      unaff_x22 = (long *)&DAT_03dc4c68;
      uStack_78 = uStack_98;
      uStack_80 = uStack_a0;
      uStack_68 = uStack_88;
      uStack_70 = uStack_90;
      puStack_b0 = auStack_c0;
      while (uVar5 = func_0x01aa8dd8(&uStack_80,_DAT_03dc4c68), uVar3 = uStack_70, (uVar5 & 1) != 0)
      {
        unaff_x20 = (long *)(uStack_70 & 0xffffffff);
        if ((((int)uStack_70 != 0) && ((int)uStack_70 != 8)) && ((int)uStack_70 != 0x65)) {
          if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          lVar8 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
          if (lVar8 == 0) goto code_r0x013514dc;
          func_0x0285d354(lVar8,uVar3 & 0xffffffff,_DAT_03d8da50);
        }
      }
      auStack_c0[0] = 0x6e;
      func_0x01aa8dd4(&uStack_80,_DAT_03e02018);
      if ((plVar2 != (long *)0x0) && (lVar8 = func_0x02416858(plVar2,0), lVar8 != 0)) {
        plVar2 = (long *)func_0x02bfbe98(lVar8,0);
        if (plVar2 != (long *)0x0) {
          iStack_a4 = -1;
code_r0x01350f28:
          unaff_x22 = (long *)&DAT_03dbb330;
          lVar8 = *plVar2;
          if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
            uVar3 = 0;
            puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
            do {
              if (*(long *)(puVar10 + -2) == _DAT_03dba668) {
                puVar7 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x130);
                goto code_r0x01350f7c;
              }
              uVar3 = uVar3 + 1;
              puVar10 = puVar10 + 4;
            } while (uVar3 < *(ushort *)(lVar8 + 0x126));
          }
          puVar7 = (undefined8 *)func_0x0109c4b4(plVar2,_DAT_03dba668,0);
code_r0x01350f7c:
          uVar3 = (*(code *)*puVar7)(plVar2,puVar7[1]);
          if ((uVar3 & 1) == 0) {
            unaff_x20 = (long *)0x0;
            puStack_b0[iStack_a4 + 1] = 0x1a2;
            goto code_r0x0135142c;
          }
          lVar8 = *plVar2;
          if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
            uVar3 = 0;
            piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
            do {
              if (*(long *)(piVar9 + -2) == _DAT_03dba668) {
                puVar7 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + 1) * 0x10 + 0x130);
                goto code_r0x01350fe4;
              }
              uVar3 = uVar3 + 1;
              piVar9 = piVar9 + 4;
            } while (uVar3 < *(ushort *)(lVar8 + 0x126));
          }
          puVar7 = (undefined8 *)func_0x0109c4b4(plVar2,_DAT_03dba668,1);
code_r0x01350fe4:
          unaff_x20 = (long *)(*(code *)*puVar7)(plVar2,puVar7[1]);
          if (unaff_x20 == (long *)0x0) {
code_r0x013514d4:
            func_0x010ec648();
code_r0x013514d8:
            func_0x010ec648();
code_r0x013514dc:
            func_0x010ec648();
          }
          else {
            if ((*(byte *)(*unaff_x20 + 0x128) < *(byte *)(_DAT_03dc0348 + 0x128)) ||
               (*(long *)(*(long *)(*unaff_x20 + 200) + (ulong)*(byte *)(_DAT_03dc0348 + 0x128) * 8
                         + -8) != _DAT_03dc0348)) {
              func_0x010ec784(unaff_x20);
              goto code_r0x013514d4;
            }
            lVar8 = func_0x025d739c(unaff_x20,0);
            if (lVar8 == 0) goto code_r0x013514d8;
            uVar3 = func_0x02181c28(lVar8,_DAT_03de5e50,0);
            if ((uVar3 & 1) != 0) goto code_r0x01351064;
            lVar8 = func_0x025d739c(unaff_x20,0);
            if (lVar8 != 0) goto code_r0x01351054;
          }
          func_0x010ec648();
          goto code_r0x013514e4;
        }
        goto code_r0x013514f4;
      }
    }
  }
code_r0x013514e4:
  func_0x010ec648();
code_r0x013514e8:
  func_0x010ec614(unaff_x22,0);
code_r0x013514f4:
  auVar11 = func_0x010ec648();
  do {
    if (auVar11._8_4_ != 1) {
      uStack_f0 = func_0x00e8b210(auVar11._0_8_);
      puStack_c8 = &UNK_013515d0;
      plStack_e0 = unaff_x20;
      plStack_d8 = plVar2;
      lStack_d0 = (long)register0x00000008 + -0x10;
      if ((bRam0000000003d70662 & 1) == 0) {
        func_0x010ec578(0xba56);
        bRam0000000003d70662 = 1;
      }
      uStack_120 = 0;
      uStack_f8 = 0;
      uStack_100 = 0;
      uStack_e8 = 0;
      uStack_108 = 0;
      uStack_110 = 0;
      uStack_130 = 0;
      uStack_128 = 0;
      if (((*(byte *)(_DAT_03dff180 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dff180 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      func_0x024d1d64(&uStack_148,_DAT_03dfc0f0);
      uStack_110 = CONCAT44(uStack_110._4_4_,0xffffffff);
      uStack_f8 = uStack_138;
      uStack_100 = uStack_140;
      uStack_108 = uStack_148;
      uStack_120 = uStack_138;
      uStack_128 = uStack_140;
      uStack_130 = uStack_148;
      func_0x01d526dc(&uStack_130,&uStack_110,_DAT_03dcfb58);
      func_0x024d1d78(&uStack_108,_DAT_03df5418);
      return;
    }
    puVar7 = (undefined8 *)func_0x00e8b870(auVar11._0_8_);
    unaff_x20 = (long *)*puVar7;
    func_0x00e8b2c0();
code_r0x0135142c:
    plVar6 = (long *)func_0x010ec630(plVar2,_DAT_03d8c438);
    if (plVar6 != (long *)0x0) {
      lVar8 = *plVar6;
      if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
        uVar3 = 0;
        puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
        do {
          if (*(long *)(puVar10 + -2) == _DAT_03d8c438) {
            puVar7 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x130);
            goto code_r0x0135149c;
          }
          uVar3 = uVar3 + 1;
          puVar10 = puVar10 + 4;
        } while (uVar3 < *(ushort *)(lVar8 + 0x126));
      }
      puVar7 = (undefined8 *)func_0x0109c4b4(plVar6,_DAT_03d8c438,0);
code_r0x0135149c:
      (*(code *)*puVar7)(plVar6,puVar7[1]);
      plVar2 = plVar6;
    }
    if (unaff_x20 == (long *)0x0) {
      return;
    }
    auVar11 = func_0x010ec614(unaff_x20,0);
  } while( true );
code_r0x01351054:
  uVar3 = func_0x02181c28(lVar8,_DAT_03dd9a48,0);
  if ((uVar3 & 1) != 0) {
code_r0x01351064:
    uVar4 = func_0x025d739c(unaff_x20,0);
    uVar3 = func_0x02176c68(uVar4,_DAT_03daddd8,0);
    if ((uVar3 & 1) != 0) {
      uVar4 = func_0x025d739c(unaff_x20,0);
      uVar3 = func_0x02176c68(uVar4,_DAT_03da45d0,0);
      if ((uVar3 & 1) != 0) {
        uVar4 = func_0x025d739c(unaff_x20,0);
        uVar3 = func_0x02176c68(uVar4,_DAT_03dd6a88,0);
        if ((uVar3 & 1) != 0) {
          uVar4 = func_0x025d739c(unaff_x20,0);
          uVar3 = func_0x02174688(uVar4,_DAT_03dbb330,0);
          if ((uVar3 & 1) != 0) {
            plVar6 = (long *)func_0x02bfbe98(unaff_x20,0);
            if (plVar6 == (long *)0x0) {
              func_0x010ec648();
              goto code_r0x013514e8;
            }
code_r0x013510e8:
            lVar8 = *plVar6;
            if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
              uVar3 = 0;
              puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
              do {
                if (*(long *)(puVar10 + -2) == _DAT_03dba668) {
                  puVar7 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x130);
                  goto code_r0x0135113c;
                }
                uVar3 = uVar3 + 1;
                puVar10 = puVar10 + 4;
              } while (uVar3 < *(ushort *)(lVar8 + 0x126));
            }
            puVar7 = (undefined8 *)func_0x0109c4b4(plVar6,_DAT_03dba668,0);
code_r0x0135113c:
            uVar3 = (*(code *)*puVar7)(plVar6,puVar7[1]);
            if ((uVar3 & 1) != 0) {
              lVar8 = *plVar6;
              if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
                uVar3 = 0;
                piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
                do {
                  if (*(long *)(piVar9 + -2) == _DAT_03dba668) {
                    puVar7 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + 1) * 0x10 + 0x130);
                    goto code_r0x013511a4;
                  }
                  uVar3 = uVar3 + 1;
                  piVar9 = piVar9 + 4;
                } while (uVar3 < *(ushort *)(lVar8 + 0x126));
              }
              puVar7 = (undefined8 *)func_0x0109c4b4(plVar6,_DAT_03dba668,1);
code_r0x013511a4:
              unaff_x22 = (long *)(*(code *)*puVar7)(plVar6,puVar7[1]);
              if (unaff_x22 != (long *)0x0) {
                if ((*(byte *)(_DAT_03dc0348 + 0x128) <= *(byte *)(*unaff_x22 + 0x128)) &&
                   (*(long *)(*(long *)(*unaff_x22 + 200) +
                              (ulong)*(byte *)(_DAT_03dc0348 + 0x128) * 8 + -8) == _DAT_03dc0348)) {
                  lVar8 = func_0x025d739c(unaff_x22,0);
                  if (lVar8 != 0) {
                    uVar3 = func_0x02181c28(lVar8,_DAT_03de5e50,0);
                    if ((uVar3 & 1) != 0) goto code_r0x01351224;
                    lVar8 = func_0x025d739c(unaff_x22,0);
                    if (lVar8 != 0) goto code_r0x01351214;
                    func_0x010ec648();
                    goto code_r0x013514f4;
                  }
                  func_0x010ec648();
                  goto code_r0x013514e8;
                }
                func_0x010ec784(unaff_x22);
                goto code_r0x013514e4;
              }
              func_0x010ec648();
              goto code_r0x013514f4;
            }
            iStack_a4 = iStack_a4 + 1;
            puStack_b0[iStack_a4] = 0x181;
            plVar6 = (long *)func_0x010ec630(plVar6,_DAT_03d8c438);
            if (plVar6 != (long *)0x0) {
              lVar8 = *plVar6;
              if ((ulong)*(ushort *)(lVar8 + 0x126) != 0) {
                uVar3 = 0;
                puVar10 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
                do {
                  if (*(long *)(puVar10 + -2) == _DAT_03d8c438) {
                    puVar7 = (undefined8 *)(lVar8 + (ulong)*puVar10 * 0x10 + 0x130);
                    goto code_r0x013512f8;
                  }
                  uVar3 = uVar3 + 1;
                  puVar10 = puVar10 + 4;
                } while (uVar3 < *(ushort *)(lVar8 + 0x126));
              }
              puVar7 = (undefined8 *)func_0x0109c4b4(plVar6,_DAT_03d8c438,0);
code_r0x013512f8:
              (*(code *)*puVar7)(plVar6,puVar7[1]);
            }
            if (iStack_a4 == -1) {
              iStack_a4 = -1;
            }
            else if (puStack_b0[iStack_a4] == 0x181) {
              iStack_a4 = iStack_a4 + (iStack_a4 >> 0x1f ^ 0xffffffffU);
              goto code_r0x01350f28;
            }
          }
          uVar4 = func_0x0240d6cc(unaff_x20,0);
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          func_0x025dbd7c(uVar4,0);
        }
      }
    }
  }
  goto code_r0x01350f28;
code_r0x01351214:
  uVar3 = func_0x02181c28(lVar8,_DAT_03dd9a48,0);
  if ((uVar3 & 1) != 0) {
code_r0x01351224:
    uVar4 = func_0x0240d6cc(unaff_x22,0);
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    func_0x025dbd7c(uVar4,0);
  }
  goto code_r0x013510e8;
}



// ===== BoardScreen$$InitObjectives @ 0x1350fe4 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void BoardScreen__InitObjectives(undefined8 *param_1)

{
  int iVar1;
  byte bVar2;
  long *plVar3;
  long lVar4;
  ulong uVar5;
  undefined8 uVar6;
  long *plVar7;
  undefined8 *puVar8;
  int *piVar9;
  uint *puVar10;
  long *unaff_x19;
  undefined8 *unaff_x21;
  long *unaff_x22;
  undefined8 *unaff_x23;
  undefined8 *unaff_x24;
  long *unaff_x25;
  long *unaff_x26;
  undefined8 *unaff_x27;
  undefined8 *unaff_x28;
  long unaff_x29;
  undefined1 auVar11 [12];
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  long *plStack_20;
  long *plStack_18;
  
code_r0x01350fe4:
  do {
    plVar3 = (long *)(*(code *)*param_1)();
    if (plVar3 == (long *)0x0) {
code_r0x013514d4:
      func_0x010ec648();
code_r0x013514d8:
      func_0x010ec648();
      func_0x010ec648();
code_r0x013514e0:
      func_0x010ec648();
code_r0x013514e4:
      func_0x010ec648();
code_r0x013514e8:
      func_0x010ec614(unaff_x22,0);
code_r0x013514f4:
      auVar11 = func_0x010ec648();
      goto code_r0x013515a4;
    }
    bVar2 = *(byte *)(*unaff_x26 + 0x128);
    if ((*(byte *)(*plVar3 + 0x128) < bVar2) ||
       (*(long *)(*(long *)(*plVar3 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x26)) {
      func_0x010ec784(plVar3);
      goto code_r0x013514d4;
    }
    lVar4 = func_0x025d739c(plVar3,0);
    if (lVar4 == 0) goto code_r0x013514d8;
    uVar5 = func_0x02181c28(lVar4,*unaff_x27,0);
    if ((uVar5 & 1) == 0) {
      lVar4 = func_0x025d739c(plVar3,0);
      if (lVar4 == 0) goto code_r0x013514e0;
      uVar5 = func_0x02181c28(lVar4,*unaff_x23,0);
      if ((uVar5 & 1) != 0) goto code_r0x01351064;
    }
    else {
code_r0x01351064:
      uVar6 = func_0x025d739c(plVar3,0);
      uVar5 = func_0x02176c68(uVar6,*unaff_x28,0);
      if ((uVar5 & 1) != 0) {
        uVar6 = func_0x025d739c(plVar3,0);
        uVar5 = func_0x02176c68(uVar6,*unaff_x24,0);
        if ((uVar5 & 1) != 0) {
          uVar6 = func_0x025d739c(plVar3,0);
          uVar5 = func_0x02176c68(uVar6,*unaff_x21,0);
          if ((uVar5 & 1) != 0) {
            uVar6 = func_0x025d739c(plVar3,0);
            uVar5 = func_0x02174688(uVar6,*unaff_x22,0);
            if ((uVar5 & 1) != 0) {
              plVar7 = (long *)func_0x02bfbe98(plVar3,0);
              if (plVar7 == (long *)0x0) {
                func_0x010ec648();
                goto code_r0x013514e8;
              }
code_r0x013510e8:
              lVar4 = *plVar7;
              if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
                uVar5 = 0;
                puVar10 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
                do {
                  if (*(long *)(puVar10 + -2) == *unaff_x25) {
                    puVar8 = (undefined8 *)(lVar4 + (ulong)*puVar10 * 0x10 + 0x130);
                    goto code_r0x0135113c;
                  }
                  uVar5 = uVar5 + 1;
                  puVar10 = puVar10 + 4;
                } while (uVar5 < *(ushort *)(lVar4 + 0x126));
              }
              puVar8 = (undefined8 *)func_0x0109c4b4(plVar7,*unaff_x25,0);
code_r0x0135113c:
              uVar5 = (*(code *)*puVar8)(plVar7,puVar8[1]);
              if ((uVar5 & 1) != 0) {
                lVar4 = *plVar7;
                if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
                  uVar5 = 0;
                  piVar9 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
                  do {
                    if (*(long *)(piVar9 + -2) == *unaff_x25) {
                      puVar8 = (undefined8 *)(lVar4 + (ulong)(*piVar9 + 1) * 0x10 + 0x130);
                      goto code_r0x013511a4;
                    }
                    uVar5 = uVar5 + 1;
                    piVar9 = piVar9 + 4;
                  } while (uVar5 < *(ushort *)(lVar4 + 0x126));
                }
                puVar8 = (undefined8 *)func_0x0109c4b4(plVar7,*unaff_x25,1);
code_r0x013511a4:
                unaff_x22 = (long *)(*(code *)*puVar8)(plVar7,puVar8[1]);
                if (unaff_x22 != (long *)0x0) {
                  bVar2 = *(byte *)(*unaff_x26 + 0x128);
                  if ((bVar2 <= *(byte *)(*unaff_x22 + 0x128)) &&
                     (*(long *)(*(long *)(*unaff_x22 + 200) + (ulong)bVar2 * 8 + -8) == *unaff_x26))
                  {
                    lVar4 = func_0x025d739c(unaff_x22,0);
                    if (lVar4 != 0) {
                      uVar5 = func_0x02181c28(lVar4,*unaff_x27,0);
                      if ((uVar5 & 1) != 0) goto code_r0x01351224;
                      lVar4 = func_0x025d739c(unaff_x22,0);
                      if (lVar4 != 0) break;
                      func_0x010ec648();
                      goto code_r0x013514f4;
                    }
                    func_0x010ec648();
                    goto code_r0x013514e8;
                  }
                  func_0x010ec784(unaff_x22);
                  goto code_r0x013514e4;
                }
                func_0x010ec648();
                goto code_r0x013514f4;
              }
              iVar1 = *(int *)(unaff_x29 + -0x94) + 1;
              *(int *)(unaff_x29 + -0x94) = iVar1;
              *(undefined4 *)(*(long *)(unaff_x29 + -0xa0) + (long)iVar1 * 4) = 0x181;
              plVar7 = (long *)func_0x010ec630(plVar7,_DAT_03d8c438);
              if (plVar7 != (long *)0x0) {
                lVar4 = *plVar7;
                if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
                  uVar5 = 0;
                  puVar10 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
                  do {
                    if (*(long *)(puVar10 + -2) == _DAT_03d8c438) {
                      puVar8 = (undefined8 *)(lVar4 + (ulong)*puVar10 * 0x10 + 0x130);
                      goto code_r0x013512f8;
                    }
                    uVar5 = uVar5 + 1;
                    puVar10 = puVar10 + 4;
                  } while (uVar5 < *(ushort *)(lVar4 + 0x126));
                }
                puVar8 = (undefined8 *)func_0x0109c4b4(plVar7,_DAT_03d8c438,0);
code_r0x013512f8:
                (*(code *)*puVar8)(plVar7,puVar8[1]);
              }
              iVar1 = *(int *)(unaff_x29 + -0x94);
              unaff_x21 = (undefined8 *)&DAT_03dd6a88;
              if (iVar1 == -1) {
                *(undefined4 *)(unaff_x29 + -0x94) = 0xffffffff;
                unaff_x22 = (long *)&DAT_03dbb330;
              }
              else {
                unaff_x22 = (long *)&DAT_03dbb330;
                if (*(int *)(*(long *)(unaff_x29 + -0xa0) + (long)iVar1 * 4) == 0x181) {
                  *(uint *)(unaff_x29 + -0x94) = iVar1 + (iVar1 >> 0x1f ^ 0xffffffffU);
                  goto code_r0x01350f28;
                }
              }
            }
            uVar6 = func_0x0240d6cc(plVar3,0);
            if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
               (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
              func_0x010ec624();
            }
            func_0x025dbd7c(uVar6,0);
          }
        }
      }
    }
code_r0x01350f28:
    lVar4 = *unaff_x19;
    if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
      uVar5 = 0;
      puVar10 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
      do {
        if (*(long *)(puVar10 + -2) == *unaff_x25) {
          puVar8 = (undefined8 *)(lVar4 + (ulong)*puVar10 * 0x10 + 0x130);
          goto code_r0x01350f7c;
        }
        uVar5 = uVar5 + 1;
        puVar10 = puVar10 + 4;
      } while (uVar5 < *(ushort *)(lVar4 + 0x126));
    }
    puVar8 = (undefined8 *)func_0x0109c4b4();
code_r0x01350f7c:
    uVar5 = (*(code *)*puVar8)();
    if ((uVar5 & 1) == 0) {
      plVar3 = (long *)0x0;
      *(undefined4 *)(*(long *)(unaff_x29 + -0xa0) + (long)(*(int *)(unaff_x29 + -0x94) + 1) * 4) =
           0x1a2;
      do {
        plVar7 = (long *)func_0x010ec630(unaff_x19,_DAT_03d8c438);
        if (plVar7 != (long *)0x0) {
          lVar4 = *plVar7;
          if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
            uVar5 = 0;
            puVar10 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
            do {
              if (*(long *)(puVar10 + -2) == _DAT_03d8c438) {
                puVar8 = (undefined8 *)(lVar4 + (ulong)*puVar10 * 0x10 + 0x130);
                goto code_r0x0135149c;
              }
              uVar5 = uVar5 + 1;
              puVar10 = puVar10 + 4;
            } while (uVar5 < *(ushort *)(lVar4 + 0x126));
          }
          puVar8 = (undefined8 *)func_0x0109c4b4(plVar7,_DAT_03d8c438,0);
code_r0x0135149c:
          (*(code *)*puVar8)(plVar7,puVar8[1]);
          unaff_x19 = plVar7;
        }
        if (plVar3 == (long *)0x0) {
          return;
        }
        auVar11 = func_0x010ec614(plVar3,0);
code_r0x013515a4:
        if (auVar11._8_4_ != 1) {
          uStack_30 = func_0x00e8b210(auVar11._0_8_);
          plStack_20 = plVar3;
          plStack_18 = unaff_x19;
          if ((bRam0000000003d70662 & 1) == 0) {
            func_0x010ec578(0xba56);
            bRam0000000003d70662 = 1;
          }
          uStack_60 = 0;
          uStack_38 = 0;
          uStack_40 = 0;
          uStack_28 = 0;
          uStack_48 = 0;
          uStack_50 = 0;
          uStack_70 = 0;
          uStack_68 = 0;
          if (((*(byte *)(_DAT_03dff180 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dff180 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          func_0x024d1d64(&uStack_88,_DAT_03dfc0f0);
          uStack_50 = CONCAT44(uStack_50._4_4_,0xffffffff);
          uStack_38 = uStack_78;
          uStack_40 = uStack_80;
          uStack_48 = uStack_88;
          uStack_60 = uStack_78;
          uStack_68 = uStack_80;
          uStack_70 = uStack_88;
          func_0x01d526dc(&uStack_70,&uStack_50,_DAT_03dcfb58);
          func_0x024d1d78(&uStack_48,_DAT_03df5418);
          return;
        }
        puVar8 = (undefined8 *)func_0x00e8b870(auVar11._0_8_);
        plVar3 = (long *)*puVar8;
        func_0x00e8b2c0();
      } while( true );
    }
    lVar4 = *unaff_x19;
    if ((ulong)*(ushort *)(lVar4 + 0x126) != 0) {
      uVar5 = 0;
      piVar9 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
      do {
        if (*(long *)(piVar9 + -2) == *unaff_x25) {
          param_1 = (undefined8 *)(lVar4 + (ulong)(*piVar9 + 1) * 0x10 + 0x130);
          goto code_r0x01350fe4;
        }
        uVar5 = uVar5 + 1;
        piVar9 = piVar9 + 4;
      } while (uVar5 < *(ushort *)(lVar4 + 0x126));
    }
    param_1 = (undefined8 *)func_0x0109c4b4();
  } while( true );
  uVar5 = func_0x02181c28(lVar4,*unaff_x23,0);
  if ((uVar5 & 1) != 0) {
code_r0x01351224:
    uVar6 = func_0x0240d6cc(unaff_x22,0);
    if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    func_0x025dbd7c(uVar6,0);
  }
  goto code_r0x013510e8;
}



// ===== BoardScreen$$OnEnable @ 0x1351488 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void BoardScreen__OnEnable(long *param_1,long param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  long *plVar2;
  long lVar3;
  ulong uVar4;
  uint *puVar5;
  long *unaff_x19;
  long unaff_x20;
  undefined1 auVar6 [12];
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  long lStack_20;
  long *plStack_18;
  
  do {
    puVar1 = (undefined8 *)func_0x0109c4b4(param_1,param_2,param_3);
    while( true ) {
      (*(code *)*puVar1)(unaff_x19,puVar1[1]);
      do {
        if (unaff_x20 == 0) {
          return;
        }
        auVar6 = func_0x010ec614(unaff_x20,0);
        if (auVar6._8_4_ != 1) {
          uStack_30 = func_0x00e8b210(auVar6._0_8_);
          lStack_20 = unaff_x20;
          plStack_18 = unaff_x19;
          if ((bRam0000000003d70662 & 1) == 0) {
            func_0x010ec578(0xba56);
            bRam0000000003d70662 = 1;
          }
          uStack_60 = 0;
          uStack_38 = 0;
          uStack_40 = 0;
          uStack_28 = 0;
          uStack_48 = 0;
          uStack_50 = 0;
          uStack_70 = 0;
          uStack_68 = 0;
          if (((*(byte *)(_DAT_03dff180 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dff180 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          func_0x024d1d64(&uStack_88,_DAT_03dfc0f0);
          uStack_50 = CONCAT44(uStack_50._4_4_,0xffffffff);
          uStack_38 = uStack_78;
          uStack_40 = uStack_80;
          uStack_48 = uStack_88;
          uStack_60 = uStack_78;
          uStack_68 = uStack_80;
          uStack_70 = uStack_88;
          func_0x01d526dc(&uStack_70,&uStack_50,_DAT_03dcfb58);
          func_0x024d1d78(&uStack_48,_DAT_03df5418);
          return;
        }
        plVar2 = (long *)func_0x00e8b870(auVar6._0_8_);
        unaff_x20 = *plVar2;
        func_0x00e8b2c0();
        param_1 = (long *)func_0x010ec630(unaff_x19,_DAT_03d8c438);
      } while (param_1 == (long *)0x0);
      lVar3 = *param_1;
      unaff_x19 = param_1;
      if ((ulong)*(ushort *)(lVar3 + 0x126) == 0) break;
      uVar4 = 0;
      puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
      while (*(long *)(puVar5 + -2) != _DAT_03d8c438) {
        uVar4 = uVar4 + 1;
        puVar5 = puVar5 + 4;
        if (*(ushort *)(lVar3 + 0x126) <= uVar4) goto code_r0x01351480;
      }
      puVar1 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x130);
    }
code_r0x01351480:
    param_3 = 0;
    param_2 = _DAT_03d8c438;
  } while( true );
}



// ===== BoardScreen$$UpdateObjectives @ 0x13515bc =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void BoardScreen__UpdateObjectives(long *param_1)

{
  long *plVar1;
  undefined8 *puVar2;
  long lVar3;
  ulong uVar4;
  uint *puVar5;
  long *unaff_x19;
  long lVar6;
  undefined1 auVar7 [12];
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  long lStack_20;
  long *plStack_18;
  
  do {
    lVar6 = *param_1;
    func_0x00e8b2c0();
    plVar1 = (long *)func_0x010ec630(unaff_x19,_DAT_03d8c438);
    if (plVar1 != (long *)0x0) {
      lVar3 = *plVar1;
      if ((ulong)*(ushort *)(lVar3 + 0x126) != 0) {
        uVar4 = 0;
        puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
        do {
          if (*(long *)(puVar5 + -2) == _DAT_03d8c438) {
            puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x130);
            goto code_r0x0135149c;
          }
          uVar4 = uVar4 + 1;
          puVar5 = puVar5 + 4;
        } while (uVar4 < *(ushort *)(lVar3 + 0x126));
      }
      puVar2 = (undefined8 *)func_0x0109c4b4(plVar1,_DAT_03d8c438,0);
code_r0x0135149c:
      (*(code *)*puVar2)(plVar1,puVar2[1]);
      unaff_x19 = plVar1;
    }
    if (lVar6 == 0) {
      return;
    }
    auVar7 = func_0x010ec614(lVar6,0);
    if (auVar7._8_4_ != 1) {
      uStack_30 = func_0x00e8b210(auVar7._0_8_);
      lStack_20 = lVar6;
      plStack_18 = unaff_x19;
      if ((bRam0000000003d70662 & 1) == 0) {
        func_0x010ec578(0xba56);
        bRam0000000003d70662 = 1;
      }
      uStack_60 = 0;
      uStack_38 = 0;
      uStack_40 = 0;
      uStack_28 = 0;
      uStack_48 = 0;
      uStack_50 = 0;
      uStack_70 = 0;
      uStack_68 = 0;
      if (((*(byte *)(_DAT_03dff180 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dff180 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      func_0x024d1d64(&uStack_88,_DAT_03dfc0f0);
      uStack_50 = CONCAT44(uStack_50._4_4_,0xffffffff);
      uStack_38 = uStack_78;
      uStack_40 = uStack_80;
      uStack_48 = uStack_88;
      uStack_60 = uStack_78;
      uStack_68 = uStack_80;
      uStack_70 = uStack_88;
      func_0x01d526dc(&uStack_70,&uStack_50,_DAT_03dcfb58);
      func_0x024d1d78(&uStack_48,_DAT_03df5418);
      return;
    }
    param_1 = (long *)func_0x00e8b870(auVar7._0_8_);
  } while( true );
}



// ===== BoardScreen$$GetObjectiveTranform @ 0x1351860 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__GetObjectiveTranform
               (undefined4 *param_1,undefined8 param_2,undefined8 param_3,long param_4)

{
  long lVar1;
  long lVar2;
  long lVar3;
  long unaff_x19;
  undefined8 uVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [12];
  undefined8 uStack_38;
  
  func_0x010ec578(*param_1);
  *(undefined1 *)(unaff_x19 + 0x667) = 1;
  if (((*(byte *)(_DAT_03e04358 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03e04358 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar1 = *(long *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10);
  if ((lVar1 != 0) && (param_4 = _DAT_03dd3d38, lVar1 = func_0x0285b9b4(lVar1,0), lVar1 != 0)) {
    if (pcRam0000000003d7ae30 == (code *)0x0) {
      pcRam0000000003d7ae30 = (code *)func_0x010ec52c(&UNK_02fa8442);
    }
                    /* WARNING: Could not recover jumptable at 0x02416974. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    lVar1 = (*pcRam0000000003d7ae30)(lVar1,0);
    return lVar1;
  }
  func_0x010ec648();
  if ((bRam0000000003d70668 & 1) == 0) {
    func_0x010ec578(0xba8f);
    bRam0000000003d70668 = 1;
  }
  lVar2 = func_0x02416e08(_DAT_03d8dee8,0);
  lVar1 = _DAT_03def3b8;
  if (lVar2 == 0) {
    lVar1 = func_0x010ec648();
    return *(long *)(lVar1 + 0x280);
  }
  if ((bRam0000000003d72a98 & 1) == 0) {
    func_0x010ec578(0x5574);
    bRam0000000003d72a98 = 1;
  }
  uStack_38 = 0;
  uVar4 = **(undefined8 **)(lVar1 + 0x30);
  if (((*(byte *)(_DAT_03da6580 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03da6580 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar4 = func_0x0294ada0(uVar4,0);
  if (lVar2 != 0) {
    func_0x024165c8(lVar2,uVar4,&uStack_38,0);
    return 0;
  }
  auVar5 = func_0x010ec648();
  if (auVar5._0_8_ != 0) {
                    /* WARNING: Could not recover jumptable at 0x018243cc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    lVar1 = (**(code **)**(undefined8 **)(auVar5._8_8_ + 0x30))(auVar5._0_8_,0);
    return lVar1;
  }
  auVar6 = func_0x010ec648();
  if ((bRam0000000003d72a99 & 1) == 0) {
    func_0x010ec578(0x5573);
    bRam0000000003d72a99 = 1;
  }
  uVar4 = **(undefined8 **)(param_4 + 0x30);
  if (((*(byte *)(_DAT_03da6580 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03da6580 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar4 = func_0x0294ada0(uVar4,0);
  if (auVar6._0_8_ != 0) {
    lVar1 = func_0x0240d8c4(auVar6._0_8_,uVar4,auVar6._8_4_ & 1,0);
    lVar2 = *(long *)(*(long *)(param_4 + 0x30) + 8);
    if ((*(byte *)(lVar2 + 0x12e) & 1) == 0) {
      func_0x0109c2b4(lVar2);
    }
    if (lVar1 != 0) {
      lVar3 = func_0x010ec630(lVar1,lVar2);
      if (lVar3 != 0) {
        return lVar3;
      }
      func_0x010ec784(lVar1,lVar2);
    }
    return 0;
  }
  auVar5 = func_0x010ec648();
  if ((bRam0000000003d72a9a & 1) == 0) {
    func_0x010ec578(0x6734);
    bRam0000000003d72a9a = 1;
  }
  uVar4 = **(undefined8 **)(auVar5._8_8_ + 0x30);
  if (((*(byte *)(_DAT_03da6580 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03da6580 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar4 = func_0x0294ada0(uVar4,0);
  lVar1 = func_0x02cd1a28(auVar5._0_8_,uVar4,0);
  lVar2 = *(long *)(*(long *)(auVar5._8_8_ + 0x30) + 8);
  if ((*(byte *)(lVar2 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar2);
  }
  if (lVar1 != 0) {
    lVar3 = func_0x010ec630(lVar1,lVar2);
    if (lVar3 != 0) {
      return lVar3;
    }
    func_0x010ec784(lVar1,lVar2);
  }
  return 0;
}



// ===== BoardScreen$$SetNoObjectiveUI @ 0x13518bc =====

void BoardScreen__SetNoObjectiveUI(undefined8 param_1)

{
  undefined8 in_stack_00000000;
  undefined8 uStack0000000000000008;
  
  uStack0000000000000008 = in_stack_00000000;
  if (pcRam0000000003d7ae30 == (code *)0x0) {
    pcRam0000000003d7ae30 = (code *)func_0x010ec52c(&UNK_02fa8442);
  }
                    /* WARNING: Could not recover jumptable at 0x02416974. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*pcRam0000000003d7ae30)(param_1,0);
  return;
}



// ===== BoardScreen$$SetNoObjectiveUI @ 0x13519f8 =====

/* WARNING: Possible PIC construction at 0x01351db8: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01351f10: Changing call to branch */
/* WARNING: Possible PIC construction at 0x01352068: Changing call to branch */
/* WARNING: Possible PIC construction at 0x013521c0: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0135206c) */
/* WARNING: Removing unreachable block (ram,0x01352070) */
/* WARNING: Removing unreachable block (ram,0x01352074) */
/* WARNING: Removing unreachable block (ram,0x01352088) */
/* WARNING: Removing unreachable block (ram,0x0135208c) */
/* WARNING: Removing unreachable block (ram,0x013520a4) */
/* WARNING: Removing unreachable block (ram,0x013520ac) */
/* WARNING: Removing unreachable block (ram,0x01351f14) */
/* WARNING: Removing unreachable block (ram,0x01351f18) */
/* WARNING: Removing unreachable block (ram,0x01351f1c) */
/* WARNING: Removing unreachable block (ram,0x01351f30) */
/* WARNING: Removing unreachable block (ram,0x01351f34) */
/* WARNING: Removing unreachable block (ram,0x01351f4c) */
/* WARNING: Removing unreachable block (ram,0x01351f54) */
/* WARNING: Removing unreachable block (ram,0x01351dbc) */
/* WARNING: Removing unreachable block (ram,0x01351dc0) */
/* WARNING: Removing unreachable block (ram,0x01351dc4) */
/* WARNING: Removing unreachable block (ram,0x01351dd8) */
/* WARNING: Removing unreachable block (ram,0x01351ddc) */
/* WARNING: Removing unreachable block (ram,0x01351df4) */
/* WARNING: Removing unreachable block (ram,0x01351dfc) */
/* WARNING: Removing unreachable block (ram,0x013521c4) */
/* WARNING: Removing unreachable block (ram,0x013521c8) */
/* WARNING: Removing unreachable block (ram,0x013521cc) */
/* WARNING: Removing unreachable block (ram,0x013521e0) */
/* WARNING: Removing unreachable block (ram,0x013521e4) */
/* WARNING: Removing unreachable block (ram,0x013521fc) */
/* WARNING: Removing unreachable block (ram,0x01352204) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__SetNoObjectiveUI(ulong param_1,float param_2,long param_3,ulong param_4)

{
  undefined **ppuVar1;
  long lVar2;
  ulong uVar3;
  ulong uVar4;
  undefined *puVar5;
  ulong uVar6;
  undefined8 uVar7;
  long lVar8;
  long lVar9;
  ulong extraout_x1;
  long extraout_x1_00;
  ulong extraout_x1_01;
  ulong extraout_x1_02;
  ulong extraout_x1_03;
  ulong extraout_x1_04;
  ulong extraout_x1_05;
  ulong extraout_x1_06;
  long extraout_x1_07;
  ulong uVar10;
  ulong uVar11;
  ulong unaff_x21;
  undefined *unaff_x22;
  undefined *unaff_x23;
  undefined8 *******unaff_x29;
  float fVar12;
  undefined8 uStack0000000000000008;
  undefined *puStack_1f0;
  undefined *puStack_1c8;
  undefined *puStack_1c0;
  ulong uStack_1b8;
  ulong uStack_1b0;
  ulong uStack_1a8;
  undefined8 *******pppppppuStack_1a0;
  undefined *puStack_198;
  undefined *puStack_190;
  ulong uStack_188;
  ulong uStack_180;
  ulong uStack_178;
  undefined8 *******pppppppuStack_170;
  undefined *puStack_168;
  undefined *apuStack_160 [2];
  ulong uStack_150;
  ulong uStack_148;
  ulong uStack_140;
  ulong uStack_138;
  undefined8 *******pppppppuStack_130;
  undefined *puStack_128;
  undefined *apuStack_120 [2];
  ulong uStack_110;
  ulong uStack_108;
  ulong uStack_100;
  ulong uStack_f8;
  undefined8 *******pppppppuStack_f0;
  undefined *puStack_e8;
  undefined *apuStack_e0 [2];
  ulong uStack_d0;
  ulong uStack_c8;
  ulong uStack_c0;
  ulong uStack_b8;
  undefined8 *******pppppppuStack_b0;
  undefined *puStack_a8;
  undefined8 *******pppppppuStack_70;
  undefined *puStack_68;
  undefined *puStack_60;
  ulong uStack_58;
  ulong uStack_50;
  ulong uStack_48;
  undefined8 *******pppppppuStack_40;
  undefined8 uStack_38;
  undefined *puStack_8;
  
  if ((param_1 & 1) == 0) {
    func_0x010ec578(0xba72);
    *(undefined1 *)(unaff_x21 + 0x66a) = 1;
  }
  if (param_3 != 0) {
    fVar12 = (float)func_0x02bf9eac(param_3,0);
    if ((param_4 & 1) == 0) {
      fVar12 = -param_2;
    }
    uStack0000000000000008 = 0;
    func_0x02bfd570(fVar12,&uStack0000000000000008,0);
    if (((*(byte *)(_DAT_03dba770 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dba770 + 0xe0) == 0))
    {
      func_0x010ec624();
    }
    func_0x02bfdd00((undefined4)uStack0000000000000008,uStack0000000000000008._4_4_,0);
    lVar2 = func_0x02bf9f5c(param_3,0);
    return lVar2;
  }
  func_0x010ec648();
  puStack_8 = &UNK_01351aac;
  if ((bRam0000000003d7066b & 1) == 0) {
    func_0x010ec578(0xba50);
    bRam0000000003d7066b = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar3 = func_0x025d93e8(extraout_x1,0,0);
  uVar4 = func_0x0182593c(_DAT_03dfb0a0,_DAT_03db4fb0);
  if ((uVar3 & 1) == 0) {
    if (extraout_x1 == 0) goto code_r0x01351bb0;
    puVar5 = (undefined *)func_0x02416858(extraout_x1,0);
  }
  else {
    lVar2 = func_0x0240bebc(0);
    if (lVar2 == 0) {
code_r0x01351bb0:
      func_0x010ec648();
      puStack_60 = &DAT_03dcac18;
      uStack_38 = &UNK_01351bb4;
      uStack_58 = uVar3 & 0xffffffff;
      uStack_50 = extraout_x1;
      uStack_48 = uVar4;
      pppppppuStack_40 = (undefined8 *******)((long)register0x00000008 + -0x10);
      if ((bRam0000000003d7066c & 1) == 0) {
        func_0x010ec578(0xba4a);
        bRam0000000003d7066c = 1;
      }
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar3 = 0;
      uVar6 = func_0x025d93e8(extraout_x1_00,0);
      uVar4 = func_0x0182593c(_DAT_03dd34a0,_DAT_03db4fb0);
      if ((uVar6 & 1) == 0) {
        if (extraout_x1_00 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_00,0);
          goto code_r0x01351c70;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x01351c70:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          ppuVar1 = (undefined **)((long)register0x00000008 + -0x30);
          uVar6 = uStack_48;
          uVar3 = uStack_50;
          unaff_x21 = uStack_58;
          puStack_1f0 = puStack_60;
          unaff_x29 = pppppppuStack_40;
          puStack_8 = uStack_38;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      ppuVar1 = apuStack_e0 + 8;
      puStack_68 = &UNK_01351cbc;
      uVar3 = uVar3 & 0xffffffff;
      pppppppuStack_70 = &pppppppuStack_40;
      if ((bRam0000000003d7066d & 1) == 0) {
        func_0x010ec578(0xba52);
        bRam0000000003d7066d = 1;
      }
      unaff_x23 = &DAT_03dcac18;
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar10 = 0;
      uVar4 = func_0x025d93e8(extraout_x1_01,0);
      unaff_x21 = func_0x0182593c(_DAT_03da1c28,_DAT_03db4fb0);
      if ((uVar4 & 1) == 0) {
        if (extraout_x1_01 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_01,0);
          goto code_r0x01351d80;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x01351d80:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          puStack_8 = &UNK_01351dbc;
          uVar4 = unaff_x21;
          uVar6 = extraout_x1_01;
          puStack_1f0 = puVar5;
          unaff_x29 = &pppppppuStack_70;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      ppuVar1 = apuStack_e0;
      apuStack_e0[0] = &DAT_03dcac18;
      puStack_a8 = &UNK_01351e14;
      uVar10 = uVar10 & 0xffffffff;
      uStack_d0 = uVar4 & 0xffffffff;
      uStack_c8 = unaff_x21;
      uStack_c0 = uVar3;
      uStack_b8 = extraout_x1_01;
      pppppppuStack_b0 = &pppppppuStack_70;
      if ((bRam0000000003d7066e & 1) == 0) {
        func_0x010ec578(0xba51);
        bRam0000000003d7066e = 1;
      }
      unaff_x23 = &DAT_03dcac18;
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar11 = 0;
      uVar4 = func_0x025d93e8(extraout_x1_02,0);
      unaff_x21 = func_0x0182593c(_DAT_03d86c48,_DAT_03db4fb0);
      if ((uVar4 & 1) == 0) {
        if (extraout_x1_02 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_02,0);
          goto code_r0x01351ed8;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x01351ed8:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          puStack_8 = &UNK_01351f14;
          uVar4 = unaff_x21;
          uVar6 = extraout_x1_02;
          uVar3 = uVar10;
          puStack_1f0 = puVar5;
          unaff_x29 = &pppppppuStack_b0;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      ppuVar1 = apuStack_120;
      apuStack_120[0] = &DAT_03dcac18;
      puStack_e8 = &UNK_01351f6c;
      uVar11 = uVar11 & 0xffffffff;
      uStack_110 = uVar4 & 0xffffffff;
      uStack_108 = unaff_x21;
      uStack_100 = uVar10;
      uStack_f8 = extraout_x1_02;
      pppppppuStack_f0 = &pppppppuStack_b0;
      if ((bRam0000000003d7066f & 1) == 0) {
        func_0x010ec578(0xba4f);
        bRam0000000003d7066f = 1;
      }
      unaff_x23 = &DAT_03dcac18;
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar3 = 0;
      uVar4 = func_0x025d93e8(extraout_x1_03,0);
      unaff_x21 = func_0x0182593c(_DAT_03daf998,_DAT_03db4fb0);
      if ((uVar4 & 1) == 0) {
        if (extraout_x1_03 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_03,0);
          goto code_r0x01352030;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x01352030:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          puStack_8 = &UNK_0135206c;
          uVar4 = unaff_x21;
          uVar6 = extraout_x1_03;
          uVar3 = uVar11;
          puStack_1f0 = puVar5;
          unaff_x29 = &pppppppuStack_f0;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      ppuVar1 = apuStack_160;
      apuStack_160[0] = &DAT_03dcac18;
      puStack_128 = &UNK_013520c4;
      unaff_x29 = &pppppppuStack_130;
      uVar3 = uVar3 & 0xffffffff;
      uStack_150 = uVar4 & 0xffffffff;
      uStack_148 = unaff_x21;
      uStack_140 = uVar11;
      uStack_138 = extraout_x1_03;
      pppppppuStack_130 = &pppppppuStack_f0;
      if ((bRam0000000003d70670 & 1) == 0) {
        func_0x010ec578(0xba4d);
        bRam0000000003d70670 = 1;
      }
      unaff_x23 = &DAT_03dcac18;
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar4 = func_0x025d93e8(extraout_x1_04,0,0);
      unaff_x21 = func_0x0182593c(_DAT_03dad8d0,_DAT_03db4fb0);
      if ((uVar4 & 1) == 0) {
        if (extraout_x1_04 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_04,0);
          goto code_r0x01352188;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x01352188:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          puStack_8 = &UNK_013521c4;
          uVar4 = unaff_x21;
          uVar6 = extraout_x1_04;
          puStack_1f0 = puVar5;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      puStack_168 = &UNK_0135221c;
      puStack_190 = (undefined *)(uVar4 & 0xffffffff);
      uStack_188 = unaff_x21;
      uStack_180 = uVar3;
      uStack_178 = extraout_x1_04;
      pppppppuStack_170 = unaff_x29;
      if ((bRam0000000003d70671 & 1) == 0) {
        func_0x010ec578(0xba4c);
        bRam0000000003d70671 = 1;
      }
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar3 = func_0x025d93e8(extraout_x1_05,0,0);
      uVar4 = func_0x0182593c(_DAT_03d87028,_DAT_03db4fb0);
      if ((uVar3 & 1) == 0) {
        if (extraout_x1_05 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_05,0);
          goto code_r0x013522d8;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x013522d8:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          ppuVar1 = apuStack_160;
          uVar6 = uStack_178;
          uVar3 = uStack_180;
          unaff_x21 = uStack_188;
          puStack_1f0 = puStack_190;
          unaff_x29 = pppppppuStack_170;
          puStack_8 = puStack_168;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      puStack_1c0 = &DAT_03dcac18;
      puStack_198 = &UNK_01352324;
      unaff_x29 = &pppppppuStack_1a0;
      uStack_1b8 = uVar3 & 0xffffffff;
      uStack_1b0 = extraout_x1_05;
      uStack_1a8 = uVar4;
      pppppppuStack_1a0 = &pppppppuStack_170;
      if ((bRam0000000003d70672 & 1) == 0) {
        func_0x010ec578(0xba54);
        bRam0000000003d70672 = 1;
      }
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar4 = func_0x025d93e8(extraout_x1_06,0,0);
      unaff_x21 = uVar4 & 0xffffffff;
      uVar6 = func_0x0182593c(_DAT_03dd6f38,_DAT_03db4fb0);
      if ((uVar4 & 1) == 0) {
        if (extraout_x1_06 != 0) {
          puVar5 = (undefined *)func_0x02416858(extraout_x1_06,0);
          goto code_r0x013523e0;
        }
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 != 0) {
          puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
code_r0x013523e0:
          if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
            func_0x010ec624(_DAT_03dcac18);
          }
          ppuVar1 = &puStack_190;
          uVar4 = uVar6;
          uVar6 = uStack_1a8;
          uVar3 = uStack_1b0;
          unaff_x21 = uStack_1b8;
          puStack_1f0 = puStack_1c0;
          unaff_x29 = pppppppuStack_1a0;
          puStack_8 = puStack_198;
          goto code_r0x01824990;
        }
      }
      func_0x010ec648();
      puStack_1f0 = &DAT_03dcac18;
      puStack_1c8 = &UNK_0135242c;
      if ((bRam0000000003d70673 & 1) == 0) {
        func_0x010ec578(0xba53);
        bRam0000000003d70673 = 1;
      }
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      uVar3 = func_0x025d93e8(extraout_x1_07,0);
      uVar4 = func_0x0182593c(_DAT_03dfcd28,_DAT_03db4fb0);
      if ((uVar3 & 1) == 0) {
        if (extraout_x1_07 == 0) goto code_r0x01352530;
        puVar5 = (undefined *)func_0x02416858(extraout_x1_07,0);
      }
      else {
        lVar2 = func_0x0240bebc(0);
        if (lVar2 == 0) {
code_r0x01352530:
          func_0x010ec648();
          if ((bRam0000000003d70674 & 1) == 0) {
            func_0x010ec578(0xba38);
            bRam0000000003d70674 = 1;
          }
          if (((*(byte *)(_DAT_03df77c0 + 0x12f) >> 1 & 1) != 0) &&
             (*(int *)(_DAT_03df77c0 + 0xe0) == 0)) {
            func_0x010ec624();
          }
          if (**(long **)(_DAT_03df77c0 + 0xb8) != 0) {
            return **(long **)(_DAT_03df77c0 + 0xb8);
          }
          func_0x010ec648();
          if ((bRam0000000003d70676 & 1) == 0) {
            func_0x010ec578(0xba8c);
            bRam0000000003d70676 = 1;
          }
          **(undefined1 **)(_DAT_03e04358 + 0xb8) = 1;
          uVar7 = func_0x010ec640(_DAT_03dc2190);
          lVar2 = func_0x0285af74(uVar7,_DAT_03df4790);
          *(undefined8 *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10) = uVar7;
          return lVar2;
        }
        puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
      }
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03dcac18);
      }
      ppuVar1 = &puStack_1c0;
      uVar3 = extraout_x1_06;
      puStack_8 = puStack_1c8;
      goto code_r0x01824990;
    }
    puVar5 = (undefined *)func_0x0240d68c(lVar2,0);
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624(_DAT_03dcac18);
  }
  ppuVar1 = (undefined **)register0x00000008;
  uVar6 = 0;
  uVar3 = param_4 & 0xffffffff;
  puStack_1f0 = unaff_x22;
code_r0x01824990:
  lVar2 = _DAT_03e03958;
  *(undefined **)((long)ppuVar1 + -0x40) = unaff_x23;
  *(undefined **)((long)ppuVar1 + -0x30) = puStack_1f0;
  *(ulong *)((long)ppuVar1 + -0x28) = unaff_x21;
  *(ulong *)((long)ppuVar1 + -0x20) = uVar3;
  *(ulong *)((long)ppuVar1 + -0x18) = uVar6;
  *(undefined8 ********)((long)ppuVar1 + -0x10) = unaff_x29;
  *(undefined **)((long)ppuVar1 + -8) = puStack_8;
  if ((bRam0000000003d72a9f & 1) == 0) {
    func_0x010ec578(0x7fea);
    bRam0000000003d72a9f = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar8 = func_0x025dbb7c(uVar4,puVar5,0,0);
  lVar2 = **(long **)(lVar2 + 0x30);
  if ((*(byte *)(lVar2 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar2);
  }
  if (lVar8 != 0) {
    lVar9 = func_0x010ec630(lVar8,lVar2);
    if (lVar9 != 0) {
      return lVar9;
    }
    func_0x010ec784(lVar8,lVar2);
  }
  return 0;
}



// ===== BoardScreen$$SetThumbImage @ 0x1352208 =====

void BoardScreen__SetThumbImage(void)

{
  return;
}



// ===== BoardScreen$$.ctor @ 0x13522e4 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen___ctor(long param_1)

{
  long lVar1;
  long lVar2;
  uint in_w9;
  long lVar3;
  
  if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xe0) == 0)) {
    func_0x010ec624(param_1);
  }
  lVar3 = _DAT_03e03958;
  if ((bRam0000000003d72a9f & 1) == 0) {
    func_0x010ec578(0x7fea);
    bRam0000000003d72a9f = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar1 = func_0x025dbb7c();
  lVar3 = **(long **)(lVar3 + 0x30);
  if ((*(byte *)(lVar3 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar3);
  }
  if (lVar1 != 0) {
    lVar2 = func_0x010ec630(lVar1,lVar3);
    if (lVar2 != 0) {
      return lVar2;
    }
    func_0x010ec784(lVar1,lVar3);
  }
  return 0;
}



// ===== BoardScreen$$.cctor @ 0x13522ec =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen___cctor(undefined8 param_1)

{
  long lVar1;
  long lVar2;
  int in_w9;
  long lVar3;
  
  if (in_w9 == 0) {
    func_0x010ec624(param_1);
  }
  lVar3 = _DAT_03e03958;
  if ((bRam0000000003d72a9f & 1) == 0) {
    func_0x010ec578(0x7fea);
    bRam0000000003d72a9f = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar1 = func_0x025dbb7c();
  lVar3 = **(long **)(lVar3 + 0x30);
  if ((*(byte *)(lVar3 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar3);
  }
  if (lVar1 != 0) {
    lVar2 = func_0x010ec630(lVar1,lVar3);
    if (lVar2 != 0) {
      return lVar2;
    }
    func_0x010ec784(lVar1,lVar3);
  }
  return 0;
}



// ===== BoardScreen$$<Awake>b__32_0 @ 0x1352340 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__<Awake>b__32_0(ulong param_1)

{
  ulong uVar1;
  undefined8 uVar2;
  long lVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  long lVar6;
  long lVar7;
  long extraout_x1;
  long unaff_x19;
  long unaff_x20;
  ulong uVar8;
  undefined8 unaff_x23;
  undefined8 unaff_x29;
  undefined *in_stack_00000000;
  ulong in_stack_00000008;
  long in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined8 in_stack_00000020;
  undefined *in_stack_00000028;
  undefined1 uStack0000000000000030;
  undefined *puStack_30;
  undefined *puStack_8;
  
  if ((param_1 & 1) == 0) {
    func_0x010ec578(0xba54);
    *(undefined1 *)(unaff_x19 + 0x672) = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar1 = func_0x025d93e8();
  uVar8 = uVar1 & 0xffffffff;
  uVar2 = func_0x0182593c(_DAT_03dd6f38,_DAT_03db4fb0);
  if ((uVar1 & 1) == 0) {
    if (unaff_x20 != 0) {
      uVar4 = func_0x02416858();
      goto code_r0x013523e0;
    }
  }
  else {
    lVar3 = func_0x0240bebc(0);
    if (lVar3 != 0) {
      uVar4 = func_0x0240d68c(lVar3,0);
code_r0x013523e0:
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03dcac18);
      }
      register0x00000008 = (BADSPACEBASE *)&uStack0000000000000030;
      uVar5 = uVar2;
      uVar2 = in_stack_00000018;
      unaff_x20 = in_stack_00000010;
      uVar8 = in_stack_00000008;
      puStack_30 = in_stack_00000000;
      unaff_x29 = in_stack_00000020;
      puStack_8 = in_stack_00000028;
      goto code_r0x01824990;
    }
  }
  func_0x010ec648();
  puStack_30 = &DAT_03dcac18;
  puStack_8 = &UNK_0135242c;
  if ((bRam0000000003d70673 & 1) == 0) {
    func_0x010ec578(0xba53);
    bRam0000000003d70673 = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar1 = func_0x025d93e8(extraout_x1,0);
  uVar5 = func_0x0182593c(_DAT_03dfcd28,_DAT_03db4fb0);
  if ((uVar1 & 1) == 0) {
    if (extraout_x1 == 0) goto code_r0x01352530;
    uVar4 = func_0x02416858(extraout_x1,0);
  }
  else {
    lVar3 = func_0x0240bebc(0);
    if (lVar3 == 0) {
code_r0x01352530:
      func_0x010ec648();
      if ((bRam0000000003d70674 & 1) == 0) {
        func_0x010ec578(0xba38);
        bRam0000000003d70674 = 1;
      }
      if (((*(byte *)(_DAT_03df77c0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03df77c0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      if (**(long **)(_DAT_03df77c0 + 0xb8) != 0) {
        return **(long **)(_DAT_03df77c0 + 0xb8);
      }
      func_0x010ec648();
      if ((bRam0000000003d70676 & 1) == 0) {
        func_0x010ec578(0xba8c);
        bRam0000000003d70676 = 1;
      }
      **(undefined1 **)(_DAT_03e04358 + 0xb8) = 1;
      uVar2 = func_0x010ec640(_DAT_03dc2190);
      lVar3 = func_0x0285af74(uVar2,_DAT_03df4790);
      *(undefined8 *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10) = uVar2;
      return lVar3;
    }
    uVar4 = func_0x0240d68c(lVar3,0);
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624(_DAT_03dcac18);
  }
code_r0x01824990:
  lVar3 = _DAT_03e03958;
  *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x23;
  *(undefined **)((long)register0x00000008 + -0x30) = puStack_30;
  *(ulong *)((long)register0x00000008 + -0x28) = uVar8;
  *(long *)((long)register0x00000008 + -0x20) = unaff_x20;
  *(undefined8 *)((long)register0x00000008 + -0x18) = uVar2;
  *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
  *(undefined **)((long)register0x00000008 + -8) = puStack_8;
  if ((bRam0000000003d72a9f & 1) == 0) {
    func_0x010ec578(0x7fea);
    bRam0000000003d72a9f = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar6 = func_0x025dbb7c(uVar5,uVar4,0,0);
  lVar3 = **(long **)(lVar3 + 0x30);
  if ((*(byte *)(lVar3 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar3);
  }
  if (lVar6 != 0) {
    lVar7 = func_0x010ec630(lVar6,lVar3);
    if (lVar7 != 0) {
      return lVar7;
    }
    func_0x010ec784(lVar6,lVar3);
  }
  return 0;
}



// ===== BoardScreen$$<Awake>b__32_1 @ 0x1352348 =====

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

long BoardScreen__<Awake>b__32_1(long param_1)

{
  ulong uVar1;
  undefined8 uVar2;
  long lVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  long lVar6;
  long lVar7;
  long extraout_x1;
  long unaff_x19;
  long unaff_x20;
  ulong uVar8;
  undefined8 unaff_x23;
  undefined8 unaff_x29;
  undefined *in_stack_00000000;
  ulong in_stack_00000008;
  long in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined8 in_stack_00000020;
  undefined *in_stack_00000028;
  undefined1 uStack0000000000000030;
  undefined *puStack_30;
  undefined *puStack_8;
  
  func_0x010ec578(**(undefined4 **)(param_1 + 0x918));
  *(undefined1 *)(unaff_x19 + 0x672) = 1;
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar1 = func_0x025d93e8();
  uVar8 = uVar1 & 0xffffffff;
  uVar2 = func_0x0182593c(_DAT_03dd6f38,_DAT_03db4fb0);
  if ((uVar1 & 1) == 0) {
    if (unaff_x20 != 0) {
      uVar4 = func_0x02416858();
      goto code_r0x013523e0;
    }
  }
  else {
    lVar3 = func_0x0240bebc(0);
    if (lVar3 != 0) {
      uVar4 = func_0x0240d68c(lVar3,0);
code_r0x013523e0:
      if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
        func_0x010ec624(_DAT_03dcac18);
      }
      register0x00000008 = (BADSPACEBASE *)&uStack0000000000000030;
      uVar5 = uVar2;
      uVar2 = in_stack_00000018;
      unaff_x20 = in_stack_00000010;
      uVar8 = in_stack_00000008;
      puStack_30 = in_stack_00000000;
      unaff_x29 = in_stack_00000020;
      puStack_8 = in_stack_00000028;
      goto code_r0x01824990;
    }
  }
  func_0x010ec648();
  puStack_30 = &DAT_03dcac18;
  puStack_8 = &UNK_0135242c;
  if ((bRam0000000003d70673 & 1) == 0) {
    func_0x010ec578(0xba53);
    bRam0000000003d70673 = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  uVar1 = func_0x025d93e8(extraout_x1,0);
  uVar5 = func_0x0182593c(_DAT_03dfcd28,_DAT_03db4fb0);
  if ((uVar1 & 1) == 0) {
    if (extraout_x1 == 0) goto code_r0x01352530;
    uVar4 = func_0x02416858(extraout_x1,0);
  }
  else {
    lVar3 = func_0x0240bebc(0);
    if (lVar3 == 0) {
code_r0x01352530:
      func_0x010ec648();
      if ((bRam0000000003d70674 & 1) == 0) {
        func_0x010ec578(0xba38);
        bRam0000000003d70674 = 1;
      }
      if (((*(byte *)(_DAT_03df77c0 + 0x12f) >> 1 & 1) != 0) &&
         (*(int *)(_DAT_03df77c0 + 0xe0) == 0)) {
        func_0x010ec624();
      }
      if (**(long **)(_DAT_03df77c0 + 0xb8) != 0) {
        return **(long **)(_DAT_03df77c0 + 0xb8);
      }
      func_0x010ec648();
      if ((bRam0000000003d70676 & 1) == 0) {
        func_0x010ec578(0xba8c);
        bRam0000000003d70676 = 1;
      }
      **(undefined1 **)(_DAT_03e04358 + 0xb8) = 1;
      uVar2 = func_0x010ec640(_DAT_03dc2190);
      lVar3 = func_0x0285af74(uVar2,_DAT_03df4790);
      *(undefined8 *)(*(long *)(_DAT_03e04358 + 0xb8) + 0x10) = uVar2;
      return lVar3;
    }
    uVar4 = func_0x0240d68c(lVar3,0);
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624(_DAT_03dcac18);
  }
code_r0x01824990:
  lVar3 = _DAT_03e03958;
  *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x23;
  *(undefined **)((long)register0x00000008 + -0x30) = puStack_30;
  *(ulong *)((long)register0x00000008 + -0x28) = uVar8;
  *(long *)((long)register0x00000008 + -0x20) = unaff_x20;
  *(undefined8 *)((long)register0x00000008 + -0x18) = uVar2;
  *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
  *(undefined **)((long)register0x00000008 + -8) = puStack_8;
  if ((bRam0000000003d72a9f & 1) == 0) {
    func_0x010ec578(0x7fea);
    bRam0000000003d72a9f = 1;
  }
  if (((*(byte *)(_DAT_03dcac18 + 0x12f) >> 1 & 1) != 0) && (*(int *)(_DAT_03dcac18 + 0xe0) == 0)) {
    func_0x010ec624();
  }
  lVar6 = func_0x025dbb7c(uVar5,uVar4,0,0);
  lVar3 = **(long **)(lVar3 + 0x30);
  if ((*(byte *)(lVar3 + 0x12e) & 1) == 0) {
    func_0x0109c2b4(lVar3);
  }
  if (lVar6 != 0) {
    lVar7 = func_0x010ec630(lVar6,lVar3);
    if (lVar7 != 0) {
      return lVar7;
    }
    func_0x010ec784(lVar6,lVar3);
  }
  return 0;
}



// ===== FinanceOverview$$DrawScreen @ 0x186ac7c =====

undefined1  [16] FinanceOverview__DrawScreen(long param_1,undefined8 param_2)

{
  long unaff_x20;
  undefined1 in_stack_00000000 [16];
  
  func_0x00e8a1b0(param_2,unaff_x20 + param_1 + 0x20);
  return in_stack_00000000;
}



// FinanceOverview$$InitButtons @ 0x186acc8  -- DECOMPILE FAILED

// ===== FinanceOverview$$DrawDetailed @ 0x186b0b8 =====

void FinanceOverview__DrawDetailed(void)

{
  undefined8 *unaff_x19;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  
  unaff_x19[2] = in_stack_00000018;
  unaff_x19[1] = in_stack_00000010;
  *unaff_x19 = in_stack_00000008;
  return;
}



// FinanceOverview$$DrawSponsor @ 0x186b0dc  -- DECOMPILE FAILED

// FinanceOverview$$DrawClubZone @ 0x186baf4  -- DECOMPILE FAILED

// FinanceOverview$$DrawSummary @ 0x186c8f0  -- DECOMPILE FAILED

// FinanceOverview$$DrawPrizeMoney @ 0x186d1b4  -- DECOMPILE FAILED

// FinanceOverview$$DrawIncome @ 0x186d374  -- DECOMPILE FAILED

// ===== FinanceOverview$$DrawOutgoings @ 0x186e710 =====

void FinanceOverview__DrawOutgoings(void)

{
  return;
}



// FinanceOverview$$SwitchTab @ 0x186fa38  -- DECOMPILE FAILED

// FinanceOverview$$DrawLeagueBox @ 0x186fca0  -- DECOMPILE FAILED

// FinanceOverview$$DrawContCupBox @ 0x1870188  -- DECOMPILE FAILED

// ===== FinanceOverview$$DrawDomesticCupBox @ 0x1870af4 =====

void FinanceOverview__DrawDomesticCupBox(void)

{
  undefined8 *unaff_x19;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined8 in_stack_00000020;
  undefined8 in_stack_00000028;
  
  func_0x00e8a1b0();
  unaff_x19[4] = in_stack_00000028;
  unaff_x19[1] = in_stack_00000010;
  *unaff_x19 = in_stack_00000008;
  unaff_x19[3] = in_stack_00000020;
  unaff_x19[2] = in_stack_00000018;
  return;
}



// ===== FinanceOverview$$DrawWorldCupBox @ 0x18714c0 =====

void FinanceOverview__DrawWorldCupBox(void)

{
  undefined8 *unaff_x19;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  
  func_0x00e8a1b0();
  unaff_x19[2] = in_stack_00000018;
  unaff_x19[1] = in_stack_00000010;
  *unaff_x19 = in_stack_00000008;
  return;
}



// FinanceOverview$$DrawSuperCupBox @ 0x1871e38  -- DECOMPILE FAILED

