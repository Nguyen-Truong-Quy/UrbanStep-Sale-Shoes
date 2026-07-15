$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$sourcePath = Join-Path $root "chuc-nang-nghiep-vu-usecase.md"
$outputDir = Join-Path $root "docs\usecases"
$markdownPath = Join-Path $outputDir "urbanstep-usecase-specification.md"
$htmlPath = Join-Path $outputDir "urbanstep-usecase-specification.html"
$docxPath = Join-Path $outputDir "urbanstep-usecase-specification.docx"

New-Item -ItemType Directory -Path $outputDir -Force | Out-Null

function Decode-Utf8Base64 {
    param([string]$Value)

    return [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($Value))
}

function Get-NormalizedText {
    param([string]$Text)

    if ([string]::IsNullOrWhiteSpace($Text)) {
        return ""
    }

    $formD = $Text.Normalize([Text.NormalizationForm]::FormD)
    $builder = New-Object System.Text.StringBuilder

    foreach ($char in $formD.ToCharArray()) {
        $category = [Globalization.CharUnicodeInfo]::GetUnicodeCategory($char)
        if ($category -ne [Globalization.UnicodeCategory]::NonSpacingMark) {
            [void]$builder.Append($char)
        }
    }

    $normalized = $builder.ToString().Normalize([Text.NormalizationForm]::FormC)
    $normalized = $normalized.Replace([string][char]272, 'D').Replace([string][char]273, 'd')
    return $normalized
}

function Test-IsLogoutAction {
    param([string]$Action)

    $normalizedAction = Get-NormalizedText $Action
    return $normalizedAction -match '^Dang xuat'
}

function Get-ActionProfile {
    param([string]$Action)

    if (Test-IsLogoutAction $Action) {
        return "logout"
    }

    $normalizedAction = Get-NormalizedText $Action

    if ($normalizedAction -match '^Dang nhap') { return "login" }
    if ($normalizedAction -match '^(Xem|Tim kiem|Loc)') { return "query" }
    if ($normalizedAction -match '^(Tao|Them|Dang ky|Khoi tao|Gui cau hoi)') { return "create" }
    if ($normalizedAction -match '^(Sua|Cap nhat|Khoa|Mo khoa|Danh dau|Chon|Bo chon|Chuyen|Hoan tat|Khoi phuc|Doi soat|Tinh|Gan|Bo gan)') { return "update" }
    if ($normalizedAction -match '^(Xoa|Huy)') { return "delete" }
    if ($normalizedAction -match '^(Thanh toan|Chon phuong thuc thanh toan|Khoi tao thanh toan|Checkout|Di den trang checkout|Xem ket qua thanh toan)') { return "payment" }
    if ($normalizedAction -match '(gio hang)') { return "cart" }
    if ($normalizedAction -match '(don hang|giao hang|command)') { return "order" }

    return "generic"
}

function Get-ActorPrecondition {
    param(
        [string]$Actor,
        [string]$Action
    )

    if (Test-IsLogoutAction $Action) {
        return (Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgxJFhbmcgxJHEg25nIG5o4bqtcCB0csOqbiBmcm9udGVuZDsgdHLDrG5oIGR1eeG7h3QgY8OzIHRo4buDIMSRYW5nIGzGsHUgY29va2llIHJlZnJlc2hfdG9rZW4u")
    }

    switch ($Actor) {
        "Anonymous" { return (Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jGsGEgxJHEg25nIG5o4bqtcCwgaOG7hyB0aOG7kW5nIMSRYW5nIGhv4bqhdCDEkeG7mW5nIGLDrG5oIHRoxrDhu51uZy4=") }
        "Customer" { return (Decode-Utf8Base64 "S2jDoWNoIGjDoG5nIMSRw6MgxJHEg25nIG5o4bqtcCB2w6AgY8OzIHF1eeG7gW4gc+G7rSBk4bulbmcgY2jhu6ljIG7Eg25nIHTGsMahbmcg4bupbmcu") }
        "Admin" { return (Decode-Utf8Base64 "UXXhuqNuIHRy4buLIHZpw6puIMSRw6MgxJHEg25nIG5o4bqtcCB2w6AgY8OzIHF1eeG7gW4gdHJ1eSBj4bqtcCBwYWNrYWdlIG5naGnhu4dwIHbhu6UgdMawxqFuZyDhu6luZy4=") }
        default { return (Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgxJFhbmcg4bufIHRy4bqhbmcgdGjDoWkgaOG7o3AgbOG7hyDEkeG7gyB0aOG7sWMgaGnhu4duIGNo4bupYyBuxINuZy4=") }
    }
}

function Get-Description {
    param(
        [string]$PackageName,
        [string]$Action,
        [string]$Actor
    )

    if (Test-IsLogoutAction $Action) {
        return ((Decode-Utf8Base64 "Q2hvIHBow6lwIHswfSBr4bq/dCB0aMO6YyBwaGnDqm4gxJHEg25nIG5o4bqtcCBoaeG7h24gdOG6oWkgYuG6sW5nIGPDoWNoIHbDtCBoaeG7h3UgaMOzYSByZWZyZXNoIHRva2VuIHRyw6puIGjhu4cgdGjhu5FuZyB2w6AgeMOzYSB0aMO0bmcgdGluIHjDoWMgdGjhu7FjIHBow61hIHRyw6xuaCBkdXnhu4d0Lg==") -f $Actor)
    }

    return ((Decode-Utf8Base64 "Q2hvIHBow6lwIHswfSB0aOG7sWMgaGnhu4duIG5naGnhu4dwIHbhu6UgInsxfSIgdHJvbmcgcGFja2FnZSAiezJ9IiwgYuG6o28gxJHhuqNtIMSRw7puZyB2YWkgdHLDsiB2w6AgcGjhuqNuIGjhu5NpIMSR4bqneSDEkeG7pyBr4bq/dCBxdeG6oyB44butIGzDvS4=") -f $Actor, $Action, $PackageName)
}

function Get-Trigger {
    param(
        [string]$Action,
        [string]$Actor
    )

    if (Test-IsLogoutAction $Action) {
        return ((Decode-Utf8Base64 "ezB9IG5o4bqlbiBuw7p0IGhv4bq3YyBjaOG7jW4gbWVudSAixJDEg25nIHh14bqldCIgdHLDqm4gZ2lhbyBkaeG7h24u") -f $Actor)
    }

    return ((Decode-Utf8Base64 "ezB9IGNo4buNbiBjaOG7qWMgbsSDbmcgInsxfSIgdOG7qyBnaWFvIGRp4buHbiBob+G6t2MgxJFp4buBdSBoxrDhu5tuZyBuZ2hp4buHcCB24bulIGxpw6puIHF1YW4u") -f $Actor, $Action)
}

function Get-PostCondition {
    param([string]$Action)

    $normalizedAction = Get-NormalizedText $Action

    if (Test-IsLogoutAction $Action) {
        return (Decode-Utf8Base64 "UGhpw6puIMSRxINuZyBuaOG6rXAgaGnhu4duIHThuqFpIHRyw6puIGZyb250ZW5kIMSRxrDhu6NjIHjDs2E7IGNvb2tpZSByZWZyZXNoX3Rva2VuIGLhu4sgeMOzYSBraOG7j2kgdHLDrG5oIGR1eeG7h3Q7IHJlZnJlc2ggdG9rZW4gdHJvbmcgREIgxJHGsOG7o2MgxJHDoW5oIGThuqV1IHbDtCBoaeG7h3UgbuG6v3UgdMOsbSB0aOG6pXku")
    }

    if ($normalizedAction -match '^(Xem|Tim kiem|Loc)') {
        return (Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIHbhu4EgxJHDum5nIHRow7VuZyB0aW4gdGhlbyB5w6p1IGPhuqd1OyBraMO0bmcgbMOgbSB0aGF5IMSR4buVaSBk4buvIGxp4buHdSBuZ2hp4buHcCB24bulLg==")
    }

    if ($normalizedAction -match '^(Tao|Them|Dang ky|Khoi tao|Checkout|Thanh toan|Gui)') {
        return (Decode-Utf8Base64 "ROG7ryBsaeG7h3UgbeG7m2kgxJHGsOG7o2MgZ2hpIG5o4bqtbiB0aMOgbmggY8O0bmcgdsOgIGhp4buDbiB0aOG7iyB0cuG6oW5nIHRow6FpIGPhuq1wIG5o4bqtdCBjaG8gbmfGsOG7nWkgZMO5bmcu")
    }

    if ($normalizedAction -match '^(Sua|Cap nhat|Khoa|Mo khoa|Danh dau|Chon|Bo chon|Chuyen|Hoan tat|Khoi phuc)') {
        return (Decode-Utf8Base64 "ROG7ryBsaeG7h3UgaGnhu4duIGPDsyDEkcaw4bujYyBj4bqtcCBuaOG6rXQgdGjDoG5oIGPDtG5nIHbDoCBsxrB1IHbhur90IHRy4bqhbmcgdGjDoWkgbeG7m2kgdHJvbmcgaOG7hyB0aOG7kW5nLg==")
    }

    if ($normalizedAction -match '^(Xoa|Huy|Dang xuat)') {
        return (Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIGdoaSBuaOG6rW4gdGhhbyB0w6FjIGxv4bqhaSBi4buPIGhv4bq3YyBr4bq/dCB0aMO6YyBwaGnDqm4gbMOgbSB2aeG7h2MgdGhlbyDEkcO6bmcgecOqdSBj4bqndS4=")
    }

    return (Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIGhvw6BuIHThuqV0IHjhu60gbMO9IHVzZSBjYXNlIHbDoCBwaOG6o24gaOG7k2kga+G6v3QgcXXhuqMgY2hvIG5nxrDhu51pIGTDuW5nLg==")
}

function Get-ErrorSituations {
    param([string]$Action)

    $normalizedAction = Get-NormalizedText $Action

    $items = [System.Collections.Generic.List[string]]::new()
    if (Test-IsLogoutAction $Action) {
        $items.Add((Decode-Utf8Base64 "S2jDtG5nIGPDsyBjb29raWUgcmVmcmVzaF90b2tlbiB0cm9uZyByZXF1ZXN0Lg=="))
        $items.Add((Decode-Utf8Base64 "UmVmcmVzaCB0b2tlbiBraMO0bmcgdOG7k24gdOG6oWkgdHJvbmcgY8ahIHPhu58gZOG7ryBsaeG7h3Uu"))
        $items.Add((Decode-Utf8Base64 "TOG7l2kga2hpIGfhu41pIEFQSSBsb2dvdXQgdOG7qyBmcm9udGVuZCBob+G6t2MgbOG7l2kgdHJ1eSBj4bqtcCBEQiBraGkgdsO0IGhp4buHdSBow7NhIHRva2VuLg=="))
        return $items
    }

    $items.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcga2jDtG5nIGPDsyBxdXnhu4FuIGhv4bq3YyBwaGnDqm4gbMOgbSB2aeG7h2Mga2jDtG5nIGjhu6NwIGzhu4cu"))
    $items.Add((Decode-Utf8Base64 "ROG7ryBsaeG7h3UgxJHhuqd1IHbDoG8ga2jDtG5nIGjhu6NwIGzhu4cgaG/hurdjIGLhuqNuIGdoaSBt4bulYyB0acOqdSBraMO0bmcgdOG7k24gdOG6oWku"))
    $items.Add((Decode-Utf8Base64 "Q8OzIGzhu5dpIGjhuqEgdOG6p25nIGtoaSB0cnV5IGPhuq1wIGPGoSBz4bufIGThu68gbGnhu4d1IGhv4bq3YyBk4buLY2ggduG7pSBsacOqbiBxdWFuLg=="))

    if ($normalizedAction -match '^(Thanh toan|Khoi tao thanh toan|Xem ket qua thanh toan)') {
        $items[1] = (Decode-Utf8Base64 "UGhpw6puIHRoYW5oIHRvw6FuIGtow7RuZyBo4bujcCBs4buHLCDEkcOjIGjhur90IGjhuqFuIGhv4bq3YyBwaOG6o24gaOG7k2kgY+G7lW5nIHRoYW5oIHRvw6FuIGtow7RuZyDEkcO6bmcu")
    } elseif ($normalizedAction -match '^(Them san pham vao gio hang|Cap nhat so luong|Tao don hang|Them san pham vao don hang)') {
        $items[1] = (Decode-Utf8Base64 "U+G6o24gcGjhuqltIGhv4bq3YyBiaeG6v24gdGjhu4Mga2jDtG5nIHThu5NuIHThuqFpLCBuZ+G7q25nIGtpbmggZG9hbmcgaG/hurdjIGtow7RuZyDEkeG7pyB04buTbiBraG8u")
    } elseif ($normalizedAction -match '^(Khoa tai khoan|Mo khoa tai khoan|Xoa|Huy)') {
        $items[1] = (Decode-Utf8Base64 "xJDhu5FpIHTGsOG7o25nIG5naGnhu4dwIHbhu6Uga2jDtG5nIHThu5NuIHThuqFpLCDEkWFuZyBi4buLIHLDoG5nIGJ14buZYyBob+G6t2Mga2jDtG5nIOG7nyB0cuG6oW5nIHRow6FpIGNobyBwaMOpcCB0aGFvIHTDoWMu")
    }

    return $items
}

function Get-SystemStateInError {
    param([string]$Action)

    $normalizedAction = Get-NormalizedText $Action

    if (Test-IsLogoutAction $Action) {
        return (Decode-Utf8Base64 "TuG6v3UgbOG7l2kgeOG6o3kgcmEg4bufIGJhY2tlbmQsIGZyb250ZW5kIHbhuqtuIGNo4bunIMSR4buZbmcgeMOzYSBhdXRoIHN0YXRlIGPhu6VjIGLhu5kgdsOgIMSRaeG7gXUgaMaw4bubbmcgduG7gSB0cmFuZyDEkcSDbmcgbmjhuq1wOyB0cuG6oW5nIHRow6FpIHRva2VuIHRyb25nIERCIGPDsyB0aOG7gyBjaMawYSB0aGF5IMSR4buVaS4=")
    }

    if ($normalizedAction -match '^(Xem|Tim kiem|Loc)') {
        return (Decode-Utf8Base64 "S2jDtG5nIHRoYXkgxJHhu5VpIGThu68gbGnhu4d1OyBo4buHIHRo4buRbmcgZ2nhu68gbmd1ecOqbiB0cuG6oW5nIHRow6FpIHRyxrDhu5tjIGtoaSB5w6p1IGPhuqd1IMSRxrDhu6NjIGfhu51pLg==")
    }

    return (Decode-Utf8Base64 "S2jDtG5nIGdoaSBuaOG6rW4gdGhheSDEkeG7lWkgbmdoaeG7h3AgduG7pTsgbeG7jWkgY+G6rXAgbmjhuq10IGThu58gZGFuZyBwaOG6o2kgxJHGsOG7o2Mgcm9sbGJhY2sgaG/hurdjIGLhu4sgdOG7qyBjaOG7kWku")
}

function Get-StandardFlow {
    param(
        [string]$Action,
        [string]$Actor
    )

    $normalizedAction = Get-NormalizedText $Action

    if ($normalizedAction -match '^(Doi soat|Tinh|Gan|Bo gan)') {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIGLhuqNuIGdoaSBj4bqnbiBjaOG7iW5oIHPhu61hIGhv4bq3YyB0aGFvIHTDoWMgdHLhuqFuZyB0aMOhaS4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgdGhheSDEkeG7lWkgdGjDtG5nIHRpbiBj4bqnbiBj4bqtcCBuaOG6rXQgaG/hurdjIHjDoWMgbmjhuq1uIHRoYW8gdMOhYyB0cuG6oW5nIHRow6FpLg=="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSBj4bqtcCBuaOG6rXQgbMOqbiBiYWNrZW5kLg=="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIHRy4bqhbmcgdGjDoWkgaGnhu4duIHThuqFpLCB2YWxpZGF0ZSBk4buvIGxp4buHdSB2w6AgbMawdSB0aGF5IMSR4buVaS4="))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIGPhuq1wIG5o4bqtdCB0aMOgbmggY8O0bmcgdsOgIGhp4buDbiB0aOG7iyB0cuG6oW5nIHRow6FpIG3hu5tpLg=="))
        return $steps
    }

    $profile = Get-ActionProfile $Action

    if ($profile -eq "logout") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add(((Decode-Utf8Base64 "ezB9IGNo4buNbiBjaOG7qWMgbsSDbmcgIsSQxINuZyB4deG6pXQiIHRyw6puIGdpYW8gZGnhu4duLg==") -f $Actor))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7jWkgQVBJIFBPU1QgL2FwaS9hdXRoL2xvZ291dCBtw6Aga2jDtG5nIGPhuqduIG5o4bqtcCB0aMOqbSBk4buvIGxp4buHdS4="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCDEkeG7jWMgY29va2llIHJlZnJlc2hfdG9rZW4gdOG7qyByZXF1ZXN0IGhp4buHbiB04bqhaS4="))
        $steps.Add((Decode-Utf8Base64 "TuG6v3UgY29va2llIHThu5NuIHThuqFpLCBo4buHIHRo4buRbmcgYsSDbSB0b2tlbiwgdMOsbSByZWZyZXNoIHRva2VuIHRyb25nIERCIHbDoCDEkcOhbmggZOG6pXUgSW52YWxpZGF0ZWQgPSB0cnVlIGtoaSB0w6xtIHRo4bqleS4="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCB4w7NhIGNvb2tpZSByZWZyZXNoX3Rva2VuIGto4buPaSByZXNwb25zZSB2w6AgdHLhuqMgduG7gSB0aMO0bmcgYsOhbyDEkcSDbmcgeHXhuqV0IHRow6BuaCBjw7RuZy4="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgbHXDtG4geMOzYSBhdXRoIHN0YXRlIGPhu6VjIGLhu5kgdsOgIMSRaeG7gXUgaMaw4bubbmcgbmfGsOG7nWkgZMO5bmcgduG7gSB0cmFuZyAvbG9naW4u"))
        return $steps
    }

    if ($profile -eq "login") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRp4bq/cCBuaOG6rW4gecOqdSBj4bqndSDEkcSDbmcgbmjhuq1wIHThu6sgZ2lhbyBkaeG7h24u"))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIG5ow6AgY3VuZyBj4bqlcCDEkcSDbmcgbmjhuq1wIHbDoCBj4bqlcCBxdXnhu4FuIHjDoWMgdGjhu7FjIG7hur91IMSRxrDhu6NjIHnDqnUgY+G6p3Uu"))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgdG9rZW4gaG/hurdjIGThu68gbGnhu4d1IHjDoWMgdGjhu7FjIGzDqm4gYmFja2VuZC4="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCB4w6FjIHRo4buxYyB24bubaSBuaMOgIGN1bmcgY+G6pXAsIHThuqFvIGFjY2VzcyB0b2tlbi9yZWZyZXNoIHRva2VuIHbDoCBnw6FuIGNvb2tpZSBwaGnDqm4u"))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIHRow7RuZyB0aW4gdMOgaSBraG/huqNuIMSRxINuZyBuaOG6rXAgdGjDoG5oIGPDtG5nIHbDoCBjaHV54buDbiBuZ8aw4budaSBkw7luZyB2w6BvIGjhu4cgdGjhu5FuZy4="))
        return $steps
    }

    if ($profile -eq "query") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgbeG7nyBjaOG7qWMgbsSDbmcgdsOgIG5o4bqtcCB0acOqdSBjaMOtIHRyYSBj4bupdSBob+G6t2MgY2jhu41uIGLhu5kgbOG7jWMgY+G6p24gw6FwIGThu6VuZy4="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSBs4bqleSBk4buvIGxp4buHdSBsw6puIGJhY2tlbmQgdGhlbyB0acOqdSBjaMOtIGhp4buHbiB04bqhaS4="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIMSRaeG7gXUga2nhu4duIHRydXkgY+G6rXAsIHRydXkgduG6pW4gZOG7ryBsaeG7h3UgcGjDuSBo4bujcCB2w6AgxJHDs25nIGfDs2kga+G6v3QgcXXhuqMu"))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGRhbmggc8OhY2ggaG/hurdjIHRow7RuZyB0aW4gY2hpIHRp4bq/dCDEkeG7gyBoaeG7g24gdGjhu4sgbMOqbiBnaWFvIGRp4buHbi4="))
        return $steps
    }

    if ($profile -eq "create") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgbeG7nyBmb3JtIGNo4bupYyBuxINuZyB04bqhbyBt4bubaS4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgbmjhuq1wIHRow7RuZyB0aW4gY+G6p24gdOG6oW8gdsOgIHjDoWMgbmjhuq1uIGzGsHUu"))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgZOG7ryBsaeG7h3UgdOG6oW8gbeG7m2kgbMOqbiBiYWNrZW5kLg=="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIGjhu6NwIGzhu4cgbmdoaeG7h3AgduG7pSwgdOG6oW8gYuG6o24gZ2hpIG3hu5tpIHbDoCBsxrB1IHh14buRbmcgY8ahIHPhu58gZOG7ryBsaeG7h3Uu"))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIHThuqFvIHRow6BuaCBjw7RuZyB2w6AgaGnhu4NuIHRo4buLIGThu68gbGnhu4d1IHbhu6thIHThuqFvIGhv4bq3YyBkYW5oIHPDoWNoIMSRw6MgY+G6rXAgbmjhuq10Lg=="))
        return $steps
    }

    if ($profile -eq "update") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIGLhuqNuIGdoaSBj4bqnbiBjaOG7iW5oIHPhu61hIGhv4bq3YyB0aGFvIHTDoWMgdHLhuqFuZyB0aMOhaS4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgdGhheSDEkeG7lWkgdGjDtG5nIHRpbiBj4bqnbiBj4bqtcCBuaOG6rXQgaG/hurdjIHjDoWMgbmjhuq1uIHRoYW8gdMOhYyB0cuG6oW5nIHRow6FpLg=="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSBj4bqtcCBuaOG6rXQgbMOqbiBiYWNrZW5kLg=="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIHRy4bqhbmcgdGjDoWkgaGnhu4duIHThuqFpLCB2YWxpZGF0ZSBk4buvIGxp4buHdSB2w6AgbMawdSB0aGF5IMSR4buVaS4="))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIGPhuq1wIG5o4bqtdCB0aMOgbmggY8O0bmcgdsOgIGhp4buDbiB0aOG7iyB0cuG6oW5nIHRow6FpIG3hu5tpLg=="))
        return $steps
    }

    if ($profile -eq "delete") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIGLhuqNuIGdoaSBj4bqnbiB4w7NhIGhv4bq3YyBo4buneS4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgeMOhYyBuaOG6rW4gdGhhbyB0w6FjIHjDs2EgaG/hurdjIGjhu6d5IHRyw6puIGdpYW8gZGnhu4duLg=="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSB4w7NhIGhv4bq3YyBo4buneSBsw6puIGJhY2tlbmQu"))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIHLDoG5nIGJ14buZYyBk4buvIGxp4buHdSwgdGjhu7FjIGhp4buHbiB4w7NhIGhv4bq3YyBjaHV54buDbiB0cuG6oW5nIHRow6FpIGjhu6d5IHBow7kgaOG7o3Au"))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIHRow6BuaCBjw7RuZyB2w6AgY+G6rXAgbmjhuq10IGzhuqFpIGRhbmggc8OhY2ggaG/hurdjIHRy4bqhbmcgdGjDoWkgYuG6o24gZ2hpLg=="))
        return $steps
    }

    if ($profile -eq "payment") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIHPhuqNuIHBo4bqpbSBob+G6t2MgxJHGoW4gaMOgbmcgY+G6p24gdGhhbmggdG/DoW4gdsOgIG3hu58gbcOgbiBow6xuaCBjaGVja291dC4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIHBoxrDGoW5nIHRo4bupYyB0aGFuaCB0b8OhbiBob+G6t2MgeMOhYyBuaOG6rW4gdGjDtG5nIHRpbiB0aGFuaCB0b8Ohbi4="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSBjaGVja291dCBob+G6t2Mga2jhu59pIHThuqFvIHRoYW5oIHRvw6FuIGzDqm4gYmFja2VuZC4="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIMSRxqFuIGjDoG5nLCB04buVbmcgdGnhu4FuLCBwaMawxqFuZyB0aOG7qWMgdGhhbmggdG/DoW4gdsOgIHThuqFvIGdpYW8gZOG7i2NoIHTGsMahbmcg4bupbmcu"))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIHRoYW5oIHRvw6FuLCDEkcaw4budbmcgZOG6q24gdGhhbmggdG/DoW4gaG/hurdjIHRy4bqhbmcgdGjDoWkgxJHGoW4gaMOgbmcgc2F1IGNoZWNrb3V0Lg=="))
        return $steps
    }

    if ($profile -eq "cart") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIHPhuqNuIHBo4bqpbSBob+G6t2MgbeG7pWMgdHJvbmcgZ2nhu48gaMOgbmcgY+G6p24gdGhhbyB0w6FjLg=="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgdGhheSDEkeG7lWkgc+G7kSBsxrDhu6NuZywgdHLhuqFuZyB0aMOhaSBjaOG7jW4gbXVhIGhv4bq3YyB4w6FjIG5o4bqtbiB0aMOqbS94w7NhIHPhuqNuIHBo4bqpbS4="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSB0aGF5IMSR4buVaSBnaeG7jyBow6BuZyBsw6puIGJhY2tlbmQu"))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIHThu5NuIGtobywgdMOtbmggaOG7o3AgbOG7hyBj4bunYSBiaeG6v24gdGjhu4MgdsOgIGPhuq1wIG5o4bqtdCBk4buvIGxp4buHdSBnaeG7jyBow6BuZy4="))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGdp4buPIGjDoG5nIHNhdSBj4bqtcCBuaOG6rXQgxJHhu4MgZ2lhbyBkaeG7h24gcmVuZGVyIGzhuqFpLg=="))
        return $steps
    }

    if ($profile -eq "order") {
        $steps = [System.Collections.Generic.List[string]]::new()
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgY2jhu41uIMSRxqFuIGjDoG5nIGhv4bq3YyB0aGFvIHTDoWMgduG6rW4gaMOgbmggY+G6p24gdGjhu7FjIGhp4buHbi4="))
        $steps.Add((Decode-Utf8Base64 "TmfGsOG7nWkgZMO5bmcgbmjhuq1wIGThu68gbGnhu4d1IGLhu5Ugc3VuZyBu4bq/dSBjw7MgaG/hurdjIHjDoWMgbmjhuq1uIHRoYW8gdMOhYyB0csOqbiDEkcahbiBow6BuZy4="))
        $steps.Add((Decode-Utf8Base64 "RnJvbnRlbmQgZ+G7rWkgecOqdSBj4bqndSB0aGFvIHTDoWMgxJHGoW4gaMOgbmcgbMOqbiBiYWNrZW5kLg=="))
        $steps.Add((Decode-Utf8Base64 "QmFja2VuZCBraeG7g20gdHJhIHRy4bqhbmcgdGjDoWkgxJHGoW4gaGnhu4duIHThuqFpLCDEkWnhu4F1IGtp4buHbiBuZ2hp4buHcCB24bulIHbDoCB0aOG7sWMgaGnhu4duIGPhuq1wIG5o4bqtdCB0xrDGoW5nIOG7qW5nLg=="))
        $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIGvhur90IHF14bqjIHRow6BuaCBjw7RuZyBjw7luZyB0cuG6oW5nIHRow6FpIMSRxqFuIGjDoG5nIG3hu5tpLg=="))
        return $steps
    }

    $steps = [System.Collections.Generic.List[string]]::new()
    $steps.Add(((Decode-Utf8Base64 "ezB9IHRydXkgY+G6rXAgY2jhu6ljIG7Eg25nICJ7MX0iLg==") -f $Actor, $Action))
    $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIGtp4buDbSB0cmEgcGhpw6puIGzDoG0gdmnhu4djLCBxdXnhu4FuIHRydXkgY+G6rXAgdsOgIG5n4buvIGPhuqNuaCBuZ2hp4buHcCB24bulIGxpw6puIHF1YW4u"))
    $steps.Add(((Decode-Utf8Base64 "ezB9IG5o4bqtcCBob+G6t2MgY2jhu41uIHRow7RuZyB0aW4gY+G6p24gdGhp4bq/dCDEkeG7gyB0aOG7sWMgaGnhu4duIHVzZSBjYXNlLg==") -f $Actor))
    $steps.Add((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIGtp4buDbSB0cmEgdMOtbmggaOG7o3AgbOG7hyBj4bunYSBk4buvIGxp4buHdSB2w6AgdGjhu7FjIGhp4buHbiB44butIGzDvSBuZ2hp4buHcCB24bulIHTGsMahbmcg4bupbmcu"))
    $steps.Add(((Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRy4bqjIHbhu4Ega+G6v3QgcXXhuqMgdGjDoG5oIGPDtG5nLCDEkeG7k25nIHRo4budaSBoaeG7g24gdGjhu4sgdGjDtG5nIHRpbiBj4bqtcCBuaOG6rXQgY2hvIHswfS4=") -f $Actor))

    if ($normalizedAction -match '^(Xem|Tim kiem|Loc)') {
        $steps[2] = ((Decode-Utf8Base64 "ezB9IG5o4bqtcCB0acOqdSBjaMOtIHRyYSBj4bupdSBob+G6t2MgY2jhu41uIGLhu5kgbOG7jWMgY+G6p24gw6FwIGThu6VuZy4=") -f $Actor)
        $steps[3] = (Decode-Utf8Base64 "SOG7hyB0aOG7kW5nIHRydXkgduG6pW4gZOG7ryBsaeG7h3UgdGjhu49hIMSRaeG7gXUga2nhu4duIHbDoCBz4bqvcCB44bq/cCBr4bq/dCBxdeG6oyB0aGVvIG5n4buvIGPhuqNuaCBoaeG7g24gdGjhu4su")
    }

    return $steps
}

function Get-AlternativeFlows {
    param([string]$Action)

    $normalizedAction = Get-NormalizedText $Action

    $profile = Get-ActionProfile $Action

    if ($profile -eq "logout") {
        $flows = [System.Collections.Generic.List[string]]::new()
        $flows.Add((Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyAzOiBu4bq/dSByZXF1ZXN0IGtow7RuZyBjw7MgY29va2llIHJlZnJlc2hfdG9rZW4sIGJhY2tlbmQgYuG7jyBxdWEgYsaw4bubYyB2w7QgaGnhu4d1IGjDs2EgdG9rZW4sIHbhuqtuIHjDs2EgY29va2llIHBow61hIHJlc3BvbnNlIHbDoCB0cuG6oyB0aMOgbmggY8O0bmcu"))
        $flows.Add((Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyA0OiBu4bq/dSByZWZyZXNoIHRva2VuIGtow7RuZyB0w6xtIHRo4bqleSB0cm9uZyBEQiwgYmFja2VuZCBjaOG7iSBnaGkgbG9nLCB24bqrbiB4w7NhIGNvb2tpZSB2w6AgdHLhuqMgdGjDoG5oIGPDtG5nLg=="))
        $flows.Add((Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyAyIGhv4bq3YyBixrDhu5tjIDQ6IG7hur91IGfhu41pIEFQSSBob+G6t2MgeOG7rSBsw70gYmFja2VuZCB0aOG6pXQgYuG6oWksIGZyb250ZW5kIHbhuqtuIHjDs2EgYXV0aCBzdGF0ZSBj4bulYyBi4buZIHbDoCDEkWnhu4F1IGjGsOG7m25nIHbhu4EgdHJhbmcgxJHEg25nIG5o4bqtcCB0cm9uZyBraOG7kWkgZmluYWxseS4="))
        return $flows
    }

    $flows = [System.Collections.Generic.List[string]]::new()
    $flows.Add((Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyB44butIGzDvSBiYWNrZW5kOiBu4bq/dSBk4buvIGxp4buHdSBraMO0bmcgaOG7o3AgbOG7hyBob+G6t2MgdHLhuqFuZyB0aMOhaSBoaeG7h24gdOG6oWkga2jDtG5nIGNobyBwaMOpcCB0aGFvIHTDoWMsIGjhu4cgdGjhu5FuZyB04burIGNo4buRaSB5w6p1IGPhuqd1IHbDoCB0cuG6oyB0aMO0bmcgYsOhbyBs4buXaS4="))
    $flows.Add((Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyB44butIGzDvSBiYWNrZW5kOiBu4bq/dSBjw7MgbOG7l2kgaOG6oSB04bqnbmcgaG/hurdjIGzhu5dpIGPGoSBz4bufIGThu68gbGnhu4d1LCBo4buHIHRo4buRbmcga2jDtG5nIGdoaSBuaOG6rW4gdGhheSDEkeG7lWkgdsOgIHRy4bqjIHRow7RuZyBiw6FvIHRo4bqldCBi4bqhaS4="))

    if ($normalizedAction -match '^(Xem|Tim kiem|Loc)') {
        $flows[1] = (Decode-Utf8Base64 "VOG6oWkgYsaw4bubYyA0OiBu4bq/dSBraMO0bmcgY8OzIGThu68gbGnhu4d1IHBow7kgaOG7o3AsIGjhu4cgdGjhu5FuZyBoaeG7g24gdGjhu4sgZGFuaCBzw6FjaCBy4buXbmcgaG/hurdjIHRow7RuZyBiw6FvIGtow7RuZyB0w6xtIHRo4bqleSBr4bq/dCBxdeG6oy4=")
    }

    return $flows
}

function Convert-MarkdownToHtml {
    param([string[]]$Lines)

    $html = [System.Collections.Generic.List[string]]::new()
    $html.Add('<!DOCTYPE html>')
    $html.Add('<html lang="vi">')
    $html.Add('<head>')
    $html.Add('  <meta charset="utf-8" />')
    $html.Add('  <title>UrbanStep Use Case Specification</title>')
    $html.Add('  <style>')
    $html.Add('    body { font-family: Arial, sans-serif; line-height: 1.35; font-size: 11pt; margin: 24px; }')
    $html.Add('    h1 { font-size: 20pt; text-align: center; margin-bottom: 18px; }')
    $html.Add('    h2 { font-size: 16pt; margin-top: 24px; margin-bottom: 12px; color: #1f4e79; }')
    $html.Add('    h3 { font-size: 13pt; margin-top: 18px; margin-bottom: 8px; }')
    $html.Add('    p, li { margin: 4px 0; }')
    $html.Add('    ul { margin-top: 4px; margin-bottom: 8px; }')
    $html.Add('  </style>')
    $html.Add('</head>')
    $html.Add('<body>')

    $inList = $false

    foreach ($rawLine in $Lines) {
        $line = [System.Net.WebUtility]::HtmlEncode($rawLine)

        if ($line -match '^### (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h3>{0}</h3>' -f $Matches[1]))
            continue
        }

        if ($line -match '^## (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h2>{0}</h2>' -f $Matches[1]))
            continue
        }

        if ($line -match '^# (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h1>{0}</h1>' -f $Matches[1]))
            continue
        }

        if ($line -match '^\- (.+)$') {
            if (-not $inList) {
                $html.Add('<ul>')
                $inList = $true
            }
            $html.Add(('<li>{0}</li>' -f $Matches[1]))
            continue
        }

        if ($inList) {
            $html.Add('</ul>')
            $inList = $false
        }

        if ([string]::IsNullOrWhiteSpace($rawLine)) {
            $html.Add('<p></p>')
        } else {
            $html.Add(('<p>{0}</p>' -f $line))
        }
    }

    if ($inList) {
        $html.Add('</ul>')
    }

    $html.Add('</body>')
    $html.Add('</html>')
    return $html
}

$content = [System.IO.File]::ReadAllLines($sourcePath, [System.Text.Encoding]::UTF8)
$packages = [System.Collections.Generic.List[object]]::new()
$currentPackage = $null
$currentPurpose = ""
$currentActor = $null
$currentActors = $null
$metaLineIndex = 0

foreach ($line in $content) {
    if ($line.StartsWith('## Package: ')) {
        if ($null -ne $currentPackage) {
            $packages.Add([pscustomobject]@{
                Name = $currentPackage
                Purpose = $currentPurpose
                Actors = $currentActors
            })
        }

        $currentPackage = $line.Substring(12).Trim()
        $currentPurpose = ""
        $currentActor = $null
        $currentActors = [ordered]@{}
        $metaLineIndex = 0
        continue
    }

    if ($null -eq $currentPackage) {
        continue
    }

    if ($line.StartsWith('**') -and $line.Contains(':')) {
        $metaLineIndex++
        if ($metaLineIndex -eq 2) {
            $parts = $line.Split(':', 2)
            if ($parts.Length -eq 2) {
                $currentPurpose = $parts[1].Replace('**', '').Trim()
            }
        }
        continue
    }

    if ($line -match '^###\s+(.+?)\s+') {
        $currentActor = $Matches[1].Trim()
        if (-not $currentActors.Contains($currentActor)) {
            $currentActors[$currentActor] = [System.Collections.Generic.List[string]]::new()
        }
        continue
    }

    if ($line.StartsWith('- ') -and $null -ne $currentActor) {
        $currentActors[$currentActor].Add($line.Substring(2).Trim())
    }
}

if ($null -ne $currentPackage) {
    $packages.Add([pscustomobject]@{
        Name = $currentPackage
        Purpose = $currentPurpose
        Actors = $currentActors
    })
}

$lines = [System.Collections.Generic.List[string]]::new()
$lines.Add(('# {0}' -f (Decode-Utf8Base64 "xJDhurdjIFThuqMgVXNlIENhc2UgTmdoaeG7h3AgVuG7pSBVcmJhblN0ZXA=")))
$lines.Add('')
$lines.Add((Decode-Utf8Base64 "VMOgaSBsaeG7h3UgbsOgeSB04buVbmcgaOG7o3AgdG/DoG4gYuG7mSB1c2UgY2FzZSBuZ2hp4buHcCB24bulIHRoZW8gdOG7q25nIHBhY2thZ2UgY+G7p2EgaOG7hyB0aOG7kW5nIFVyYmFuU3RlcCBTYWxlIFNob2VzLg=="))
$lines.Add('')
$lines.Add((Decode-Utf8Base64 "Tmd14buTbiB04buVbmcgaOG7o3A6"))
$lines.Add('- chuc-nang-nghiep-vu-usecase.md')
$lines.Add('- WBS_Fucntion.md')
$lines.Add('')

$useCaseIndex = 1
foreach ($package in $packages) {
    $lines.Add(('## Package: {0}' -f $package.Name))
    $lines.Add('')
    $lines.Add(((Decode-Utf8Base64 "TeG7pWMgxJHDrWNoIG5naGnhu4dwIHbhu6U6IHswfQ==") -f $package.Purpose))
    $lines.Add('')

    foreach ($actorName in $package.Actors.Keys) {
        $lines.Add(('### Actor: {0}' -f $actorName))
        $lines.Add('')

        foreach ($action in $package.Actors[$actorName]) {
            $code = 'UC{0:D3}' -f $useCaseIndex
            $useCaseIndex++

            $lines.Add(('### {0} - {1}' -f $code, $action))
            $lines.Add('')
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "VMOqbg=="), $action))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "TcOj"), $code))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "TcO0IHThuqM="), (Get-Description -PackageName $package.Name -Action $action -Actor $actorName)))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "VMOhYyBuaMOibg=="), $actorName))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "U+G7sSBraeG7h24ga8OtY2ggaG/huqF0"), (Get-Trigger -Action $action -Actor $actorName)))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "VGnhu4FuIMSRaeG7gXUga2nhu4du"), (Get-ActorPrecondition -Actor $actorName -Action $action)))
            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "SOG6rXUgxJFp4buBdSBraeG7h24="), (Get-PostCondition -Action $action)))
            $lines.Add(('- {0}' -f (Decode-Utf8Base64 "VMOsbmggaHXhu5FuZyBs4buXaTo=")))

            foreach ($err in (Get-ErrorSituations -Action $action)) {
                $lines.Add(('- {0}' -f $err))
            }

            $lines.Add(('- {0}: {1}' -f (Decode-Utf8Base64 "VHLhuqFuZyB0aMOhaSBo4buHIHRo4buRbmcga2hpIGzhu5dp"), (Get-SystemStateInError -Action $action)))
            $lines.Add(('- {0}' -f (Decode-Utf8Base64 "THXhu5NuZyBjaMOtbmg6")))

            $step = 1
            foreach ($flow in (Get-StandardFlow -Action $action -Actor $actorName)) {
                $lines.Add(('- {0}' -f ((Decode-Utf8Base64 "Qsaw4bubYyB7MH06IHsxfQ==") -f $step, $flow)))
                $step++
            }

            $lines.Add(('- {0}' -f (Decode-Utf8Base64 "THXhu5NuZyB0aGF5IHRo4bq/Og==")))
            $altStep = 1
            foreach ($alt in (Get-AlternativeFlows -Action $action)) {
                $lines.Add(('- {0}' -f ((Decode-Utf8Base64 "THXhu5NuZyB0aGF5IHRo4bq/IHswfTogezF9") -f $altStep, $alt)))
                $altStep++
            }
            $lines.Add('')
        }
    }
}

[System.IO.File]::WriteAllLines($markdownPath, $lines, [System.Text.Encoding]::UTF8)

$htmlLines = Convert-MarkdownToHtml -Lines $lines
[System.IO.File]::WriteAllLines($htmlPath, $htmlLines, [System.Text.Encoding]::UTF8)

$word = $null
$document = $null
try {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $document = $word.Documents.Open($htmlPath)
    $document.SaveAs([string]$docxPath, 16)
} finally {
    if ($null -ne $document) {
        $document.Close()
    }
    if ($null -ne $word) {
        $word.Quit()
    }
}

Write-Output "Generated:"
Write-Output $markdownPath
Write-Output $htmlPath
Write-Output $docxPath
