# Report template contract

- Reference: `E:\User\КП_Алексюк_323.docx`, read-only source, 3.26 MB. It contains one A4 portrait section, 2 cm top/bottom margins, 3 cm left and 1 cm right margins, with 1.25 cm header/footer offsets.
- Preserve the original cover page, approval table, college/university headings, and the centered `СОДЕРЖАНИЕ` heading. Change only topic, author, and group values.
- Main text roles: `Normal` for justified body paragraphs with first-line indent about 1.25 cm and 1.15 line spacing; `Heading 1` for centered bold chapter-level headings; `Heading 2` for bold subsection headings; `List Paragraph` for task/step lists; `Caption` for centered figure/table captions; `Листинг` for 10 pt Courier New code.
- Existing flow: cover, contents, introduction, Chapter 1 (three subsections), Chapter 2 (four subsections), conclusion, literature, appendices. New report follows these roles and sequence for the bookstore project.
- Source has 15 tables: first table is part of the title page; later tables, diagrams, code and screenshots relate to the medical system and are removed from the new report. New tables use the same `Normal Table` style and readable widths.
- Screenshot and diagram positions in the new report are text-only labels with figure captions. No medical screenshots or diagrams are retained.
- Factual basis: current BookDealer project files, `BookDealerScript.sql`, `AddCartQuantity.sql`, `AddDeliveryAddress.sql`, generated EDMX/entities and WPF pages. Stack verified from project: C#, WPF/XAML, .NET Framework 4.7.2, Entity Framework 6.5.2, SQL Server.
- TOC is retained as a Word field and set to update on open; cached entries need to match the new headings and may be refreshed in Word.
- Fidelity gate: preserve section/page geometry, cover table and styles; render the final document and inspect representative pages if a renderer is available. Packaged LibreOffice was not found on PATH in this environment.
