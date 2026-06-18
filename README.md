XR Immersive Casual Ball Game (HoloLens 2)

기존 어린이 체험형 콘텐츠를 XR 환경으로 확장하여, 사용자 이동 및 회전과 무관하게 시야 방향을 기준으로 인터랙션이 발생하는 캐주얼 공 게임 시스템을 설계 및 구현하였다.
본 프로젝트는 혼합현실 환경에서의 현존감(Presence)과 몰입감(Immersion) 향상을 목표로 한다.

Core Design Goals
Head-tracked 환경에서 자연스럽게 동작하는 시선 기반 인터랙션 구조 설계
물리 기반 상호작용을 통한 직관적인 사용자 피드백 강화
XR 환경 특성을 고려한 경량 오브젝트 관리 및 최적화 구조 적용
게임화 요소를 활용한 행동 유도형 UX 설계

Key Features & Technical Implementation
View-Oriented Projectile System
사용자 위치 및 회전과 무관하게 Head Pose 방향 기준 발사 로직 구현
월드 좌표계가 아닌 카메라 forward vector 기반 투사 방향 결정
XR 환경에서 입력 왜곡 없이 일관된 조작 경험 제공

Spatial-Aware Object Orientation
생성되는 오브젝트가 사용자 시점을 향하도록 자동 정렬
Billboard 방식이 아닌 런타임 방향 벡터 기반 회전 처리 적용
시각적 추적성을 강화하여 XR 환경에서의 인지 부담 감소

Physics Variability System
Rigidbody 기반 물리 상호작용에 대해 Mass, Drag, Angular Drag 값을 런타임에서 랜덤화
매 실행마다 다른 물리 결과를 생성하여 반복 플레이 다양성 확보
자연스러운 궤적 변화를 통해 비결정적 인터랙션 구현

XR Optimization Architecture (HoloLens 2)
제한된 디바이스 성능을 고려한 오브젝트 생명주기 관리 구조 설계
불필요한 인스턴스 생성 및 유지 최소화
렌더링 및 물리 연산 부하를 고려한 경량화 중심 구조 적용

Gamification-Based UX Flow
공 넣기 미션 기반 목표 구조 설계
단순 입력 인터랙션을 행동-피드백-제거 루프로 확장
반복 행동을 유도하는 XR 친화적 인터랙션 구조 구성

Result
XR 환경에서 시선 기반 인터랙션 안정성 확보
물리 기반 반응을 통한 몰입감 향상
HoloLens 2 환경에서 실시간 성능 유지 및 구조 안정성 확보
게임화 요소를 통한 사용자 행동 지속성 증가
