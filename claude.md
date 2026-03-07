# Claude Context Map

Muc tieu: dinh tuyen dung thu muc Frontend va Backend de AI nap dung context khi lam viec voi du an UrbanStep.

## Frontend
- Name: UrbanStep Client
- Path (relative): ./UrbanStep-Client
- Path (absolute): D:/desktop/Bo/Nam3/HK2/MauThietKe/LiThuyet/DoAnMauTK/UrbanStep-Sale-Shoes/UrbanStep-Client
- FE docs hub (relative): ./UrbanStep-Client/docx
- FE docs hub (absolute): D:/desktop/Bo/Nam3/HK2/MauThietKe/LiThuyet/DoAnMauTK/UrbanStep-Sale-Shoes/UrbanStep-Client/docx
- FE docs folders:
  - ./UrbanStep-Client/docx/rule-code
  - ./UrbanStep-Client/docx/pattern
  - ./UrbanStep-Client/docx/template
  - ./UrbanStep-Client/docx/ui
- FE docs files can read first:
  - ./UrbanStep-Client/docx/src-overview.md
  - ./UrbanStep-Client/docx/rule-code/current-rules.md
  - ./UrbanStep-Client/docx/pattern/current-patterns.md
  - ./UrbanStep-Client/docx/template/feature-template.md
  - ./UrbanStep-Client/docx/ui/ui-guideline.md
- Notes: React client source (vi du: src/hooks/useProductVariants.js). Moi task Frontend phai doc ./UrbanStep-Client/docx/README.md truoc, sau do doc cac muc lien quan.

## Backend
- Name: UrbanStep Backend
- Main API/Web host (relative): ./UrbanStep
- Main API/Web host (absolute): D:/desktop/Bo/Nam3/HK2/MauThietKe/LiThuyet/DoAnMauTK/UrbanStep-Sale-Shoes/UrbanStep
- Supporting layers:
  - ./UrbanStep.Application
  - ./UrbanStep.Domain
  - ./UrbanStep.Infrastructure
- Notes: Khi can full backend context, nap ca 4 thu muc tren; khi can entrypoint API, uu tien ./UrbanStep (Program.cs, Controllers).

## Suggested Context Scope For AI
- Frontend-only tasks: nap ./UrbanStep-Client va doc ./UrbanStep-Client/docx theo thu tu rule-code -> pattern -> template -> ui
- Backend-only tasks: nap ./UrbanStep + cac layer lien quan
- Full-stack tasks: nap Frontend + Backend scope ben tren
