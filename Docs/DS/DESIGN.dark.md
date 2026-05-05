---
name: Academic Excellence (Dark Mode)
colors:
  surface: '#101415'
  surface-dim: '#101415'
  surface-bright: '#363a3b'
  surface-container-lowest: '#0b0f10'
  surface-container-low: '#191c1e'
  surface-container: '#1d2022'
  surface-container-high: '#272a2c'
  surface-container-highest: '#323537'
  on-surface: '#e0e3e5'
  on-surface-variant: '#c5c6cd'
  inverse-surface: '#e0e3e5'
  inverse-on-surface: '#2d3133'
  outline: '#8e9197'
  outline-variant: '#44474c'
  surface-tint: '#b9c7e0'
  primary: '#b9c7e0'
  on-primary: '#233144'
  primary-container: '#334155'
  on-primary-container: '#9eadc5'
  inverse-primary: '#515f74'
  secondary: '#bcc7de'
  on-secondary: '#263143'
  secondary-container: '#3e495d'
  on-secondary-container: '#aeb9d0'
  tertiary: '#bec6e0'
  on-tertiary: '#283044'
  tertiary-container: '#384055'
  on-tertiary-container: '#a4acc5'
  error: '#ffb4ab'
  on-error: '#690005'
  error-container: '#93000a'
  on-error-container: '#ffdad6'
  primary-fixed: '#d5e3fd'
  primary-fixed-dim: '#b9c7e0'
  on-primary-fixed: '#0d1c2f'
  on-primary-fixed-variant: '#3a485c'
  secondary-fixed: '#d8e3fb'
  secondary-fixed-dim: '#bcc7de'
  on-secondary-fixed: '#111c2d'
  on-secondary-fixed-variant: '#3c475a'
  tertiary-fixed: '#dae2fd'
  tertiary-fixed-dim: '#bec6e0'
  on-tertiary-fixed: '#131b2e'
  on-tertiary-fixed-variant: '#3f465c'
  background: '#101415'
  on-background: '#e0e3e5'
  surface-variant: '#323537'
typography:
  headline-lg:
    fontFamily: Noto Serif
    fontSize: 40px
    fontWeight: '700'
    lineHeight: '1.2'
    letterSpacing: -0.02em
  headline-md:
    fontFamily: Noto Serif
    fontSize: 32px
    fontWeight: '600'
    lineHeight: '1.25'
    letterSpacing: -0.01em
  headline-sm:
    fontFamily: Noto Serif
    fontSize: 24px
    fontWeight: '600'
    lineHeight: '1.3'
  body-lg:
    fontFamily: Work Sans
    fontSize: 18px
    fontWeight: '400'
    lineHeight: '1.6'
  body-md:
    fontFamily: Work Sans
    fontSize: 16px
    fontWeight: '400'
    lineHeight: '1.6'
  body-sm:
    fontFamily: Work Sans
    fontSize: 14px
    fontWeight: '400'
    lineHeight: '1.5'
  label-md:
    fontFamily: Work Sans
    fontSize: 12px
    fontWeight: '600'
    lineHeight: '1'
    letterSpacing: 0.05em
rounded:
  sm: 0.125rem
  DEFAULT: 0.25rem
  md: 0.375rem
  lg: 0.5rem
  xl: 0.75rem
  full: 9999px
spacing:
  unit: 4px
  gutter: 24px
  margin: 48px
  container-max: 1280px
---

## Brand & Style
This design system targets high-level academia, institutional research, and prestigious knowledge management platforms. The brand personality is authoritative, intellectual, and timelessly professional. It utilizes a **Corporate Modern** style with a focus on editorial clarity and high-density information architecture.

The dark mode adaptation transitions from a traditional paper-white aesthetic to a deep, nocturnal study environment. The goal is to evoke the feeling of a quiet, prestigious library at night—serious, focused, and free of visual clutter. The UI prioritizes content readability and structural hierarchy, ensuring that complex data sets and long-form texts remain accessible during extended periods of research.

## Colors
The color palette is built on a foundation of charcoal and slate to provide a low-strain reading environment.
- **Backgrounds:** The primary surface uses #0f172a (Deep Slate), while elevated containers and sidebars use #1e293b (Charcoal).
- **Typography:** Headlines and primary body text utilize #f8fafc (Crisp Off-white) to maintain high contrast without the harshness of pure white. Secondary text uses a muted slate gray.
- **Accents:** A refined navy blue (#334155) is used for subtle UI indicators, while a brighter, intelligent blue (#3b82f6) is reserved for critical calls to action and interactive states.

## Typography
The system employs a sophisticated pairing of an elegant serif and a functional sans-serif.
- **Headlines:** Noto Serif provides the literary authority required for academic titles. It should be used for all major section headings and article titles.
- **Body:** Work Sans is selected for its exceptional legibility in dense layouts. The line height is intentionally generous (1.6) to prevent "clumping" of text in dark mode.
- **Labels:** Small caps and increased letter spacing are applied to Work Sans for metadata, tags, and table headers to provide a distinct visual break from prose.

## Layout & Spacing
The layout follows a **Fixed Grid** model for editorial content and a **Fluid Grid** for data-heavy dashboards.
- **Rhythm:** A strict 4px baseline grid ensures vertical alignment across multi-column text layouts.
- **Density:** This design system favors high density. Use narrow gutters (24px) to maximize the amount of information visible on-screen, fitting for professional research environments.
- **Margins:** Large outer margins (48px+) are used to frame the content, creating a focused "reading lane" that prevents eye fatigue.

## Elevation & Depth
In this dark mode environment, depth is communicated through **Tonal Layers** and **Low-contrast Outlines** rather than heavy shadows.
- **Surface Z-index:** Background (#0f172a) -> Component Surface (#1e293b) -> Hover State (#334155).
- **Outlines:** Use a 1px border of #334155 for cards and input fields. This creates a crisp definition between nested elements without the "glow" effect common in less sophisticated dark modes.
- **Shadows:** If required for modals, use a tight, 15% opacity black shadow with a 10px blur to suggest lift without breaking the flat, academic aesthetic.

## Shapes
The shape language is conservative and structural.
- **Corners:** A "Soft" (0.25rem) radius is used for buttons and cards. This provides a subtle modern touch while maintaining the serious, rectilinear feel of traditional archival documents.
- **Buttons:** Use 4px corner radii. Avoid pill-shapes as they appear too casual for the academic context.
- **Icons:** Use thin-stroke (1.5px) geometric icons to match the refined weight of the Work Sans typeface.

## Components
- **Buttons:** Primary buttons use a solid Navy (#334155) with off-white text. Secondary buttons use a ghost style with a slate border.
- **Input Fields:** Dark charcoal backgrounds with a 1px slate border. The cursor and focus ring should use the Accent Blue (#3b82f6) for high visibility.
- **Cards:** Used to group research papers or data points. Cards should have no shadow, defined instead by a subtle background shift to #1e293b and a 1px border.
- **Data Tables:** High-density tables are central to this design system. Use alternating row stripes (Zebra striping) with a very subtle variance in slate tones. Headers should be all-caps Work Sans.
- **Chips/Tags:** Small, rectangular tags with a background color only 5% lighter than the surface to denote categories without distracting from the main text.
- **Citations:** A specialized component for academic references, using a smaller italicized Noto Serif to distinguish from the primary body text.