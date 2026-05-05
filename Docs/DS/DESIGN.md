---
name: Academic Excellence
colors:
  surface: '#f9f9ff'
  surface-dim: '#cfdaf2'
  surface-bright: '#f9f9ff'
  surface-container-lowest: '#ffffff'
  surface-container-low: '#f0f3ff'
  surface-container: '#e7eeff'
  surface-container-high: '#dee8ff'
  surface-container-highest: '#d8e3fb'
  on-surface: '#111c2d'
  on-surface-variant: '#44474e'
  inverse-surface: '#263143'
  inverse-on-surface: '#ecf1ff'
  outline: '#74777f'
  outline-variant: '#c4c6cf'
  surface-tint: '#465f88'
  primary: '#000a1e'
  on-primary: '#ffffff'
  primary-container: '#002147'
  on-primary-container: '#708ab5'
  inverse-primary: '#aec7f6'
  secondary: '#505f76'
  on-secondary: '#ffffff'
  secondary-container: '#d0e1fb'
  on-secondary-container: '#54647a'
  tertiary: '#080b0d'
  on-tertiary: '#ffffff'
  tertiary-container: '#1e2224'
  on-tertiary-container: '#86898b'
  error: '#ba1a1a'
  on-error: '#ffffff'
  error-container: '#ffdad6'
  on-error-container: '#93000a'
  primary-fixed: '#d6e3ff'
  primary-fixed-dim: '#aec7f6'
  on-primary-fixed: '#001b3d'
  on-primary-fixed-variant: '#2d476f'
  secondary-fixed: '#d3e4fe'
  secondary-fixed-dim: '#b7c8e1'
  on-secondary-fixed: '#0b1c30'
  on-secondary-fixed-variant: '#38485d'
  tertiary-fixed: '#e0e3e5'
  tertiary-fixed-dim: '#c4c7c9'
  on-tertiary-fixed: '#191c1e'
  on-tertiary-fixed-variant: '#444749'
  background: '#f9f9ff'
  on-background: '#111c2d'
  surface-variant: '#d8e3fb'
typography:
  h1:
    fontFamily: Playfair Display
    fontSize: 48px
    fontWeight: '700'
    lineHeight: '1.2'
    letterSpacing: -0.02em
  h2:
    fontFamily: Playfair Display
    fontSize: 32px
    fontWeight: '600'
    lineHeight: '1.25'
    letterSpacing: -0.01em
  h3:
    fontFamily: Playfair Display
    fontSize: 24px
    fontWeight: '600'
    lineHeight: '1.3'
  body-lg:
    fontFamily: Inter
    fontSize: 18px
    fontWeight: '400'
    lineHeight: '1.6'
  body-md:
    fontFamily: Inter
    fontSize: 16px
    fontWeight: '400'
    lineHeight: '1.5'
  body-sm:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: '1.5'
  label-caps:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '600'
    lineHeight: '1'
    letterSpacing: 0.05em
  code:
    fontFamily: monospace
    fontSize: 14px
    fontWeight: '400'
    lineHeight: '1.4'
spacing:
  unit: 4px
  xs: 4px
  sm: 8px
  md: 16px
  lg: 24px
  xl: 48px
  gutter: 24px
  margin: 32px
---

## Brand & Style

This design system is engineered for the rigors of high-level research, archival management, and academic publishing. The brand personality is authoritative, intellectual, and meticulous. It prioritizes the legibility of complex information over decorative flair, aiming to evoke a sense of institutional stability and clarity.

The design style is a hybrid of **Minimalism** and **Modern Corporate**, utilizing a rigorous "Swiss-style" grid to manage high data density. It avoids unnecessary ornamentation, relying on precise typography and a disciplined color palette to create visual hierarchy. The emotional response should be one of focused productivity—a "quiet" interface that recedes to let the user's research and data take center stage.

## Colors

The palette is anchored by **Deep Navy (#002147)**, representing institutional authority and used primarily for key navigational elements and primary actions. **Slate Gray (#64748B)** serves as the functional secondary color, providing soft contrast for secondary metadata and UI borders.

The background uses a **Soft White** (pure white for content areas, #F8FAFC for app backgrounds) to reduce eye strain during long reading sessions. High-contrast text is maintained by using Deep Navy or Slate Gray for all typography, ensuring accessibility and a crisp, printed-page aesthetic. Success and error states should be handled with muted, professional tones rather than vibrant neon colors.

## Typography

This design system utilizes a sophisticated typographic pairing to balance tradition with utility. **Playfair Display** (noted here as the serif headline choice) is reserved for page titles, section headers, and editorial moments, providing a scholarly, literary feel.

**Inter** is the workhorse for the entire UI. It is used for body text, data tables, navigation, and inputs. Its high x-height ensures legibility at small sizes, which is critical for data-dense research environments. 

- Use **tight tracking** for large headlines to maintain a modern look.
- Use **increased leading** (1.6x) for long-form body text to improve readability.
- Use **all-caps labels** for metadata tags and table headers to distinguish them from interactive content.

## Layout & Spacing

The layout follows a **Fixed Grid** philosophy for desktop interfaces to ensure that line lengths remain optimal for reading (typically 65–80 characters). A 12-column grid is used for the main dashboard, but data density is achieved through a 4px baseline rhythm.

Information density is managed via "Modular Compaction." Elements like data tables and sidebars use a tighter spacing scale (8px-12px), while reading views and landing sections use more generous breathing room (24px-48px). Align all elements to the 4px grid to maintain a rigid, structured appearance that signals organization and precision.

## Elevation & Depth

To maintain a clean and professional aesthetic, this design system avoids heavy shadows. Instead, it utilizes **Tonal Layers** and **Low-Contrast Outlines**.

Depth is communicated through:
1.  **Layered Backgrounds:** The primary content area is white (#FFFFFF), while the application frame or sidebar uses a soft gray (#F8FAFC) to create a subtle containment.
2.  **Hairline Borders:** Use 1px solid borders in Slate Gray at 20% opacity to define cards and sections. 
3.  **Flat Interaction:** Shadows are only used during "Active" states (e.g., a dragged item or a modal), and they must be extremely diffused and neutral, using a Deep Navy tint at 5-10% opacity.

## Shapes

The shape language is **Sharp (0px)**. To reinforce the academic and institutional tone, UI elements such as buttons, input fields, cards, and modal windows use 0px border-radii. This geometric rigidity echoes traditional architectural blueprints and printed journals. 

Circular shapes are strictly reserved for user avatars or specific status indicators to ensure they stand out against the rectilinear grid.

## Components

**Buttons:** Primary buttons are solid Deep Navy with white text. Secondary buttons are outlined in Slate Gray. Use a "Square-off" aesthetic with no padding-based rounding. All labels are in Inter (Medium).

**Data Tables:** The core of the research experience. Use 1px horizontal dividers only. Headers should be Slate Gray, uppercase, and 12px Inter. Rows should have a subtle hover state (#F1F5F9) to assist tracking across wide data sets.

**Input Fields:** Minimalist design with a 1px bottom border that transforms into a Deep Navy full border on focus. Labels sit above the field in Inter (Semi-bold).

**Chips/Tags:** Used for keywords and categories. These should be rectangular with a light gray background (#F1F5F9) and Slate Gray text. No icons unless they represent a specific action like "remove."

**Cards:** No shadows. Cards are defined by a 1px border (#E2E8F0). The header of the card should use a small Playfair Display sub-headline to maintain the academic aesthetic.

**Minimalist Iconography:** Use stroke-based icons (1.5px weight). Icons should be functional and literal—avoiding abstract metaphors. Use Slate Gray for inactive icons and Deep Navy for active states.